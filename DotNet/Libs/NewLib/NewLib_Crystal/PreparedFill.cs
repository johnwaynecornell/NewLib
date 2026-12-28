using SkiaSharp;

namespace NewLib_Skia;

/// <summary>Conservative integer-sample fill classification against original Skia geometry.
/// Borrows paths without mutation for its lifetime; use on their owning thread.
/// Independently filled elements combine by OR, not by concatenation.</summary>
public sealed class PreparedFill
{
    public delegate void RowConsumer(int row, ReadOnlySpan<byte> inside);

    /// <summary>Counts lattice samples, native reference queries and samples in
    /// conservative boundary spans. Scratch bytes counts peak array/list payload,
    /// excluding managed object headers and native Skia allocations.</summary>
    public readonly record struct Statistics(long Samples,long ReferenceQueries,long BoundarySamples,long ScratchBytes)
    {
        public static Statistics operator +(Statistics a,Statistics b) =>
            new(a.Samples+b.Samples,a.ReferenceQueries+b.ReferenceQueries,
                a.BoundarySamples+b.BoundarySamples,Math.Max(a.ScratchBytes,b.ScratchBytes));
    }

    private readonly record struct Hull(SKPoint A,SKPoint B,SKPoint C,SKPoint D,int Count,float Top,float Bottom)
    {
        internal SKPoint At(int i) => i switch {0=>A,1=>B,2=>C,_=>D};
    }
    private readonly record struct Element(SKPath Path,SKRect Bounds,bool Bounded);
    private readonly record struct Interval(int Start,int End);
    private readonly Element[] elements;
    private readonly Hull[] hulls;
    private readonly bool referenceOnly;
    private readonly double guard;
    private const double CoordinateLimit=1_000_000;
    private const int MaximumHulls=131072;

    public PreparedFill(SKPath path):this(new[]{path}) { }
    public PreparedFill(IEnumerable<SKPath> filledPaths)
    {
        ArgumentNullException.ThrowIfNull(filledPaths);
        var boundaries=new List<Hull>();
        var sources=new List<Element>();
        bool fallback=false;
        double magnitude=0;
        foreach(var path in filledPaths)
        {
            ArgumentNullException.ThrowIfNull(path);
            var bounds=path.Bounds;
            bool bounded=path.FillType is SKPathFillType.Winding or SKPathFillType.EvenOdd &&
                float.IsFinite(bounds.Left)&&float.IsFinite(bounds.Right)&&float.IsFinite(bounds.Top)&&float.IsFinite(bounds.Bottom);
            sources.Add(new(path,bounds,bounded));
            if(!bounded){fallback=true;continue;}
            magnitude=Math.Max(magnitude,Math.Max(Math.Max(Math.Abs((double)bounds.Left),Math.Abs((double)bounds.Right)),
                Math.Max(Math.Abs((double)bounds.Top),Math.Abs((double)bounds.Bottom))));
            if(fallback||magnitude>CoordinateLimit){fallback=true;continue;}
            using var iterator=path.CreateRawIterator();
            var points=new SKPoint[4];
            SKPoint start=default,current=default;
            bool active=false;
            while(true)
            {
                var verb=iterator.Next(points);
                if(verb is SKPathVerb.Done or SKPathVerb.Move or SKPathVerb.Close)
                {
                    // Contains implicitly closes open filled contours. Keep that
                    // edge here even though the distance PathAdapter does not.
                    if(active && current!=start) AddLine(current,start);
                    active=false;
                    if(verb==SKPathVerb.Done)break;
                    if(verb==SKPathVerb.Move)
                    {
                        start=current=points[0];
                        active=true;
                        Add(points,1);
                    }
                    else current=start;
                }
                else
                {
                    int count=verb switch
                    {
                        SKPathVerb.Line=>2, SKPathVerb.Quad or SKPathVerb.Conic=>3,
                        SKPathVerb.Cubic=>4, _=>0
                    };
                    // Extreme weights can magnify native rational-curve rounding
                    // even when all control coordinates are modest. Keep them
                    // on the reference path (typical SVG conics are near 1).
                    float weight=verb==SKPathVerb.Conic?iterator.ConicWeight():1;
                    if(count==0 || !float.IsFinite(weight)||weight<1e-4f||weight>1e4f)
                    {fallback=true;break;}
                    if(!active){start=points[0];active=true;}
                    Add(points,count);
                    current=points[count-1];
                }
                if(fallback)break;
            }
            void AddLine(SKPoint a,SKPoint b)
            {
                points[2]=a;points[3]=b;
                Add(points.AsSpan(2,2),2);
            }
            void Add(ReadOnlySpan<SKPoint> p,int count)
            {
                if(boundaries.Count>=MaximumHulls){fallback=true;return;}
                float top=p[0].Y,bottom=top;
                for(int i=0;i<count;i++)
                {
                    var point=p[i];
                    if(!float.IsFinite(point.X)||!float.IsFinite(point.Y)||
                       Math.Abs((double)point.X)>CoordinateLimit||Math.Abs((double)point.Y)>CoordinateLimit)
                    {fallback=true;return;}
                    magnitude=Math.Max(magnitude,Math.Max(Math.Abs((double)point.X),Math.Abs((double)point.Y)));
                    top=Math.Min(top,point.Y);bottom=Math.Max(bottom,point.Y);
                }
                boundaries.Add(new(p[0],count>1?p[1]:default,count>2?p[2]:default,
                    count>3?p[3]:default,count,top,bottom));
            }
        }
        elements=sources.ToArray();
        referenceOnly=fallback;
        hulls=fallback?[]:boundaries.OrderBy(h=>h.Top).ToArray();
        // At least a full sample of float/raster numerical headroom. For large
        // coordinates increase the guard; extreme/unsupported cases use Contains.
        guard=Math.Max(1,magnitude*2e-6);
    }

    public int HullCount => hulls.Length;
    /// <summary>Approximate managed payload retained, excluding object headers,
    /// borrowed native paths and temporary construction lists.</summary>
    public long PreparedBytes => (long)hulls.Length*44 + (long)elements.Length*(IntPtr.Size+24);
    public bool ReferenceOnly => referenceOnly;

    /// <summary>Classify integer coordinates (left+i, top+j), no half-pixel
    /// offset. The callback borrows one reusable width-byte row (0/1);
    /// it must consume it synchronously. Negative origins are valid.
    /// Unsupported/extreme coordinates fall back to original Contains.</summary>
    public Statistics ClassifyRows(int left,int top,int width,int height,RowConsumer consume)
    {
        ArgumentNullException.ThrowIfNull(consume);
        if(width<0||height<0)throw new ArgumentOutOfRangeException(nameof(width));
        if(width==0||height==0)return default;
        long right=(long)left+width-1,bottom=(long)top+height-1;
        if(right>int.MaxValue||bottom>int.MaxValue)throw new ArgumentOutOfRangeException(nameof(width));
        bool fallback=referenceOnly||Math.Max(Math.Abs((double)left),Math.Abs((double)right))>CoordinateLimit||
            Math.Max(Math.Abs((double)top),Math.Abs((double)bottom))>CoordinateLimit;
        var row=new byte[width];
        var active=new List<int>();
        var spans=new List<Interval>();
        int next=0;
        long queries=0,ambiguous=0;
        for(int j=0;j<height;j++)
        {
            int y=top+j;
            if(fallback)
            {
                ambiguous+=width;
                for(int i=0;i<width;i++)row[i]=Reference(left+i,y,false);
                consume(j,row);
                continue;
            }
            if(elements.Length==0){consume(j,row);continue;}
            double low=y-guard,high=y+guard;
            while(next<hulls.Length && hulls[next].Top<=high)
            {
                if(hulls[next].Bottom>=low)active.Add(next);
                next++;
            }
            for(int i=active.Count-1;i>=0;i--)
                if(hulls[active[i]].Bottom<low)
                {active[i]=active[^1];active.RemoveAt(active.Count-1);}
            spans.Clear();
            foreach(int index in active)
            {
                var hull=hulls[index];
                double min=double.PositiveInfinity,max=double.NegativeInfinity;
                // Intersect the convex control hull with a horizontal strip.
                // All vertex pairs are a superset of its edges; their extrema
                // therefore bound the intersection without a hull construction.
                for(int a=0;a<hull.Count;a++)
                {
                    var p=hull.At(a);
                    if(p.Y>=low&&p.Y<=high)Include(p.X);
                    for(int b=a+1;b<hull.Count;b++)
                    {
                        var q=hull.At(b);
                        if(p.Y==q.Y)continue;
                        Intersect(low,p,q);
                        Intersect(high,p,q);
                    }
                }
                if(min==double.PositiveInfinity)continue;
                double l=Math.Max(left,Math.Ceiling(min-guard)),r=Math.Min(right,Math.Floor(max+guard));
                if(l<=r)spans.Add(new((int)(l-left),(int)(r-left)+1));
                void Include(double x){min=Math.Min(min,x);max=Math.Max(max,x);}
                void Intersect(double level,SKPoint p,SKPoint q)
                {
                    if(level<Math.Min(p.Y,q.Y)||level>Math.Max(p.Y,q.Y))return;
                    Include(p.X+((double)q.X-p.X)*(level-p.Y)/((double)q.Y-p.Y));
                }
            }
            spans.Sort(static(a,b)=>a.Start.CompareTo(b.Start));
            int cursor=0,spanIndex=0;
            while(spanIndex<spans.Count)
            {
                var span=spans[spanIndex++];
                int end=span.End;
                while(spanIndex<spans.Count&&spans[spanIndex].Start<=end)
                    end=Math.Max(end,spans[spanIndex++].End);
                if(cursor<span.Start)Gap(cursor,span.Start,y);
                ambiguous+=end-span.Start;
                for(int i=span.Start;i<end;i++)row[i]=Reference(left+i,y,true);
                cursor=end;
            }
            if(cursor<width)Gap(cursor,width,y);
            consume(j,row);
        }
        return new((long)width*height,queries,ambiguous,
            row.LongLength+(long)active.Capacity*sizeof(int)+(long)spans.Capacity*2*sizeof(int));

        void Gap(int start,int end,int y)
        {
            byte value=Reference(left+start,y,true);
            row.AsSpan(start,end-start).Fill(value);
        }
        byte Reference(int x,int y,bool rejectBounds)
        {
            foreach(var element in elements)
            {
                var b=element.Bounds;
                if(rejectBounds&&element.Bounded&&(x<b.Left-guard||x>b.Right+guard||
                    y<b.Top-guard||y>b.Bottom+guard))continue;
                queries++;
                if(element.Path.Contains(x,y))return 1;
            }
            return 0;
        }
    }
}
