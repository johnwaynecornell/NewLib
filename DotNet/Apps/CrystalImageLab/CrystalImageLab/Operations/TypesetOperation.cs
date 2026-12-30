using System.Diagnostics;
using System.Text;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using NewLib_Skia;
using SkiaSharp;

namespace CrystalImageLab.Operations;

internal enum TextAlignment { Left, Center, Right }
internal enum TextStyle { Regular, Bold, Italic, BoldItalic }
internal enum TextAnchor { Center, TopLeft }
internal enum PathGeometrySource { Typography, Svg }
internal enum PathInterpretation { Silhouette, Centerline }
internal sealed record SvgSettings(string Markup, double Size, PathInterpretation Interpretation, double Rotation, TextAnchor Anchor);

internal sealed record Typography(string Text, string Family, TextStyle Style, double Size,
    double LetterSpacing, double LineSpacing, TextAlignment Alignment, bool Fit, double Rotation, TextAnchor Anchor);
internal sealed record TypesetSettings(Typography Typography, double X, double Y, double Opacity, PaletteDefinition Palette, double GeometricDetail = .8,
    SvgSettings? Svg = null, double PaletteScale = 1);

/// <summary>Immutable worker-completion snapshot; never read live worker caches on the UI thread.</summary>
internal sealed record TypographyDiagnostics(bool Preview,double Detail,int Primitives,int Regions,long Samples,double FieldMilliseconds,bool CacheHit,PathGeometrySource Source=PathGeometrySource.Typography,
    PathInterpretation Interpretation=PathInterpretation.Silhouette,double PaletteScale=1,
    double NearestMilliseconds=0,double FillPreparationMilliseconds=0,double FillMilliseconds=0,long FillReferenceQueries=0);

internal sealed class TypesetOperation : ImageOperation, IDisposable
{
    internal Parameter<PathGeometrySource> Source { get; }
    internal Parameter<string> SvgSource { get; }
    internal Parameter<double> SvgSize { get; }
    internal Parameter<PathInterpretation> Interpretation { get; }
    internal Parameter<double> TypographyPaletteScale { get; }
    internal Parameter<double> SvgPaletteScale { get; }
    internal Parameter<double> ActivePaletteScale => Source.Value==PathGeometrySource.Svg?SvgPaletteScale:TypographyPaletteScale;
    internal Parameter<string> Text { get; }
    internal Parameter<string> Family { get; }
    internal Parameter<TextStyle> Style { get; }
    internal Parameter<double> Size { get; }
    internal Parameter<double> LetterSpacing { get; }
    internal Parameter<double> LineSpacing { get; }
    internal Parameter<TextAlignment> Alignment { get; }
    internal Parameter<bool> Fit { get; }
    internal Parameter<double> X { get; }
    internal Parameter<double> Y { get; }
    internal Parameter<double> Rotation { get; }
    internal Parameter<TextAnchor> Anchor { get; }
    internal Parameter<double> Opacity { get; }
    internal Parameter<double> GeometricDetail { get; }
    internal Parameter<PaletteDefinition> Treatment { get; }
    private readonly TypographyFieldCache preview = new(), final = new();
    internal TypesetOperation() : base("typeset","Path Art","Editable path preview: drag on image; Apply renders full resolution.")
    {
        Source=Choice("geometry-source","Geometry source",PathGeometrySource.Typography);
        SvgSource=Register(new Parameter<string>("svg-source",new("SVG markup","Self-contained supported SVG geometry",
            SvgSpecimens.All[0].Markup,validate:ValidateSvg)));
        SvgSize=Number("svg-size","SVG size",.75,.01,4,"×");
        Interpretation=Choice("interpretation","Interpretation",PathInterpretation.Silhouette);
        TypographyPaletteScale=Number("text-palette-scale","Palette scale",1,.001,1000,"×");
        SvgPaletteScale=Number("svg-palette-scale","Palette scale",1,.001,1000,"×");
        Text=Register(new Parameter<string>("text",new("Text","Multiline artwork","NewAge",validate:s=>s.Length<=512?null:"At most 512 UTF-16 units.")));
        Family=Register(new Parameter<string>("family",new("Font family","Installed family or system fallback","serif",validate:s=>string.IsNullOrWhiteSpace(s)? "Enter a font family.":null)));
        Style=Choice("style","Style",TextStyle.Regular);
        Size=Number("size","Font size",120,1,2048,"px");
        LetterSpacing=Number("letter-spacing","Letter spacing",0,-100,100,"px");
        LineSpacing=Number("line-spacing","Line spacing",1.1,.25,4,"×");
        Alignment=Choice("alignment","Alignment",TextAlignment.Center);
        GeometricDetail=Number("geometric-detail","Geometric detail",.8,.02,32,"px");
        Fit=Register(new Parameter<bool>("fit",new("Auto fit","Shrink to 80% of canvas",true,permittedValues:[true,false])));
        X=Number("x","Horizontal position",.5,-2,3,"relative");
        Y=Number("y","Vertical position",.5,-2,3,"relative");
        Rotation=Number("rotation","Rotation",0,-360,360,"°");
        Anchor=Choice("anchor","Anchor",TextAnchor.Center);
        Opacity=Number("opacity","Opacity",1,0,1,"");
        Treatment=Register(new Parameter<PaletteDefinition>("treatment",new("Treatment","Signed distance in source pixels",Preset(0),
            validate:ValidatePalette)));
    }
    private Parameter<double> Number(string id,string name,double value,double low,double high,string units) =>
        Register(new Parameter<double>(id,new(name,name,value,units,new(low,high),validate:n=>double.IsFinite(n)?null:"Finite value required.")));
    private Parameter<T> Choice<T>(string id,string name,T value) where T:struct,Enum =>
        Register(new Parameter<T>(id,new(name,name,value,permittedValues:Enum.GetValues<T>())));
    private static string? ValidateSvg(string markup)
    {
        try { using var geometry=SvgPathGeometry.Parse(markup); return null; }
        catch(ArgumentException ex) { return ex.Message; }
    }
    private static string? ValidatePalette(PaletteDefinition p) => p.Stops.Any(s=>s.Color.a<0||s.Color.a>1||
        !float.IsFinite((float)s.Color.r)||!float.IsFinite((float)s.Color.g)||!float.IsFinite((float)s.Color.b))
        ? "Path Art needs float-representable RGB and alpha in [0,1].":null;

    internal static PaletteDefinition Preset(int index) => index switch
    {
        1=>new([new(-20,new(.02,.12,.4,0)),new(-8,new(.2,.6,1,.55)),new(0,new(.8,1,1,1)),
            new(2,new(.1,.2,.65,1)),new(8,new(.75,.2,1,1)),new(16,new(.1,.04,.3,1))],-20,16,PaletteBoundary.Transparent),
        2=>new([new(-5,new(1,.2,.05,0)),new(0,new(1,.65,.15,1)),new(2,new(.4,.05,.02,1)),
            new(5,new(1.3,.75,.3,1)),new(10,new(.6,.16,.06,1))],-5,10,PaletteBoundary.Transparent),
        3=>new([new(-9,new(.12,.035,.01,0)),new(-3,new(.3,.12,.02,.1)),
            new(0,new(1.1,.78,.29,1)),new(1.5,new(.21,.07,.025,1)),new(4,new(.95,.56,.14,1)),
            new(8,new(1.4,.95,.55,1)),new(14,new(.18,.28,.21,1)),new(24,new(.05,.18,.11,1))],
            -9,24,PaletteBoundary.Transparent,PaletteBoundary.Hold),
        // Prismatic Aura: authored domain and extended-range color values.
        4=>new([new(-64,new(.19,.07,.32,0)),new(-54,new(.39,.23,.88,.45)),
            new(-46,new(.14,.37,1.05,.85)),new(-38,new(.07,.8,.92,.95)),
            new(-30,new(.27,.86,.45,1)),new(-22,new(.95,.87,.28,1)),
            new(-14,new(1.1,.59,.18,1)),new(-7,new(.95,.2,.26,1)),
            new(-2,new(1.15,.65,.55,1)),new(0,new(1.15,1.08,.92,1)),
            new(2,new(.92,.87,.75,1)),new(8,new(.12,.07,.22,1))],
            -64,8,PaletteBoundary.Transparent,PaletteBoundary.Hold),
        // Celestial Plasma: authored domain and extended-range color values.
        5=>new([new(-32,new(.06,.12,.27,0)),new(-26,new(.08,.24,.52,.14)),
            new(-20,new(.32,.23,.76,.38)),new(-14,new(.68,.19,.81,.65)),
            new(-9,new(1,.38,.49,.85)),new(-5,new(1.3,.73,.36,.95)),
            new(-2,new(1.45,1.2,.81,1)),new(0,new(1.3,1.35,1.4,1)),
            new(1.5,new(.33,.85,1.2,.95)),new(4,new(.44,.27,.87,.72)),
            new(8,new(.16,.08,.29,.25)),new(12,new(.06,.05,.16,0))],
            -32,12,PaletteBoundary.Transparent,PaletteBoundary.Hold),
        _=>new([new(-12,new(.05,.4,.6,0)),new(-4,new(.1,.8,.9,.35)),new(0,new(.85,1,1,1)),
            new(2,new(.12,.25,.45,1)),new(6,new(.5,.25,.9,1)),new(12,new(.9,.8,1,1))],-12,12,PaletteBoundary.Transparent)
    };
    internal TypesetSettings Settings => new(new(Text.Value,Family.Value,Style.Value,Size.Value,LetterSpacing.Value,
        LineSpacing.Value,Alignment.Value,Fit.Value,Rotation.Value,Anchor.Value),X.Value,Y.Value,Opacity.Value,Treatment.Value,GeometricDetail.Value,
        Source.Value==PathGeometrySource.Svg?new(SvgSource.Value,SvgSize.Value,Interpretation.Value,Rotation.Value,Anchor.Value):null,
        ActivePaletteScale.Value);
    internal OperationExecution CapturePreview(TypesetSettings snapshot) =>
        new("Path Art preview", source=>preview.Render(source,snapshot,true),()=>preview.Diagnostics);
    protected override FEisel Execute(FEisel source,OperationSnapshot v) =>
        final.Render(source,new(new(v.Get(Text),v.Get(Family),v.Get(Style),v.Get(Size),v.Get(LetterSpacing),v.Get(LineSpacing),
            v.Get(Alignment),v.Get(Fit),v.Get(Rotation),v.Get(Anchor)),v.Get(X),v.Get(Y),v.Get(Opacity),v.Get(Treatment),v.Get(GeometricDetail),
            v.Get(Source)==PathGeometrySource.Svg?new(v.Get(SvgSource),v.Get(SvgSize),v.Get(Interpretation),v.Get(Rotation),v.Get(Anchor)):null,
            v.Get(Source)==PathGeometrySource.Svg?v.Get(SvgPaletteScale):v.Get(TypographyPaletteScale)),false);
    protected override string Describe(OperationSnapshot v) => v.Get(Source)==PathGeometrySource.Svg?"Path Art (SVG)":"Path Art (Typography)";
    protected override TypographyDiagnostics? CompletedDiagnostics() => final.Diagnostics;
    public void Dispose(){preview.Dispose();final.Dispose();}
}

/// <summary>Worker-owned geometry and compact signed distance cache; no UI renderer is shared.</summary>
internal sealed class TypographyFieldCache(bool normalize = true, bool instrument = false, bool legacyExpansion = false, double? maxSegmentLength = null, bool usePreparedFill = true) : IDisposable
{
    private (object Settings,int Width,int Height,double Scale)? key;
    private SvgPathGeometry? svg;
    private PathInterpretation? fieldInterpretation;
    private static object GeometryKey(TypesetSettings settings) => settings.Svg is {} s
        ? s with {Interpretation=PathInterpretation.Silhouette} : settings.Typography;
    private SKPath? path;
    private PreparedFill? preparedFill;
    private PathAdapter? raw, expanded;
    private double? expandedDetail;
    internal int ExpansionBuilds {get;private set;}
    internal TypographyDiagnostics? Diagnostics {get;private set;}
    private sealed record FieldRegion(int X,int Y,double[,] Distances);
    private readonly record struct FieldPlan(PathAdapter Geometry,double Left,double Top,double Right,double Bottom)
    {
        public double Samples => Math.Max(0,Right-Left)*Math.Max(0,Bottom-Top);
        public bool Fits => Left>=int.MinValue&&Top>=int.MinValue&&Right<=int.MaxValue&&Bottom<=int.MaxValue;
        public FieldPlan Clip(int left,int top,int right,int bottom) => this with
        {
            Left=Math.Max(Left,left),Top=Math.Max(Top,top),
            Right=Math.Min(Right,right),Bottom=Math.Min(Bottom,bottom)
        };
    }
    private FieldRegion[]? regions;
    private double margin;
    private bool partitioned, localCoverage;
    private (int Left,int Top,int Right,int Bottom) coverage;
    internal int RegionCount => regions?.Length ?? 0;
    internal long FieldSamples => regions?.Sum(r=>r.Distances.LongLength) ?? 0;
    internal int PrimitiveCount => expanded?.pathIndex ?? 0;
    internal int OriginalPrimitiveCount {get;private set;}
    internal double NearestMilliseconds {get;private set;}
    internal double FillMilliseconds {get;private set;}
    internal double FillPreparationMilliseconds {get;private set;}
    internal int FillPreparationBuilds {get;private set;}
    internal PreparedFill.Statistics FillStatistics {get;private set;}
    internal long PreparedFillBytes => preparedFill?.PreparedBytes ?? 0;
    internal PathAdapter.DistanceScanStatistics ScanStatistics {get;private set;}
    internal double PartitionMilliseconds {get;private set;}
    internal static double? ExteriorInfluence(ResolvedPalette palette) =>
        palette.Lower==PaletteBoundary.Hold && palette.Stops[0].Color.a!=0
            ? null : Math.Max(0,-palette.Minimum);
    internal int GeometryBuilds {get;private set;}
    internal int FieldBuilds {get;private set;}
    internal (double Geometry,double Expansion,double Field,double Treatment) Milliseconds {get;private set;}
    private const long MaximumSamples=8L*1024*1024;
    internal FEisel Render(FEisel source,TypesetSettings settings,bool preview)
    {
        double scale=preview?Math.Min(1,320d/Math.Max(source.Width,source.Height)):1;
        int w=Math.Max(1,(int)Math.Round(source.Width*scale)),h=Math.Max(1,(int)Math.Round(source.Height*scale));
        // Reconcile rounding with the actual preview grid; source distances remain in source pixels.
        int x=(int)Math.Round(settings.X*w),y=(int)Math.Round(settings.Y*h);
        var next=(GeometryKey(settings),source.Width,source.Height,scale);
        var interpretation=settings.Svg?.Interpretation??PathInterpretation.Silhouette;
        if(!double.IsFinite(settings.PaletteScale)||settings.PaletteScale<=0)throw new ArgumentOutOfRangeException(nameof(settings.PaletteScale));
        var timer=Stopwatch.StartNew(); double acquire=0,expand=0,field=0;
        double detail=settings.GeometricDetail*scale;
        if(!double.IsFinite(detail)||detail<=0)throw new ArgumentOutOfRangeException(nameof(settings.GeometricDetail));
        bool cacheHit=false;
        if(!Nullable.Equals(key,next))
        {
            preparedFill=null;path?.Dispose();path=null;svg?.Dispose();svg=null;raw=expanded=null;regions=null;key=null;expandedDetail=null;
            if(settings.Svg is {} svgSettings)
            {
                svg=AcquireSvg(svgSettings,source.Width,source.Height,scale);
                raw=PathAdapter.Join(svg.Elements.Select(e=>SkiaPathAdapter.Convert(e.Path)));
            }
            else
            {
                path=Acquire(settings.Typography,source.Width,source.Height,scale);
                raw=path.IsEmpty?null:SkiaPathAdapter.Convert(path);
            }
            OriginalPrimitiveCount=raw?.pathIndex??0;
            acquire=timer.Elapsed.TotalMilliseconds;key=next;GeometryBuilds++;
        }
        if(expandedDetail!=detail)
        {
            timer.Restart();expanded=null;regions=null;expandedDetail=null;
            if(raw is {pathIndex:>0})
                expanded=legacyExpansion?raw.Expand(detail):settings.Svg is null?raw.Expand(detail,maxSegmentLength):
                    raw.Expand(detail,maxSegmentLength,65536);
            expand=timer.Elapsed.TotalMilliseconds;expandedDetail=detail;ExpansionBuilds++;
        }
        var palette=settings.Palette.Resolved;
        PartitionMilliseconds=NearestMilliseconds=FillMilliseconds=FillPreparationMilliseconds=0;ScanStatistics=default;FillStatistics=default;
        if(expanded is not null)
        {
            double? extent=ExteriorInfluence(palette);
            if(extent.HasValue)extent*=settings.PaletteScale;
            // Include the possible original-curve excursion outside the
            // expanded bounds, not just the historic fixed raster padding.
            double wanted=Math.Max(0,-palette.Minimum)*settings.PaletteScale*scale+Math.Max(2,detail+1);
            if(!double.IsFinite(wanted)||wanted>int.MaxValue/4d)
                throw new InvalidOperationException("Palette influence exceeds the supported coordinate range.");
            var view=(Left:-x,Top:-y,Right:w-x,Bottom:h-y);
            bool coversView=localCoverage || (view.Left>=coverage.Left && view.Top>=coverage.Top &&
                view.Right<=coverage.Right && view.Bottom<=coverage.Bottom);
            if(regions is null || fieldInterpretation!=interpretation || margin<wanted || !coversView || (partitioned && extent is null))
            {
                timer.Restart();
                // Closed outlines allow interior distances to stay local: any ray
                // towards a different disjoint region crosses the enclosing contour.
                // Reserve extra space for the integer grid and expansion tolerance.
                var parts=normalize && extent.HasValue && (interpretation==PathInterpretation.Centerline || ClosedChains(expanded))
                    ? expanded.Split(wanted+2) : new[]{expanded};
                bool split=parts.Length>1;
                var plans=new List<FieldPlan>(parts.Length);
                foreach(var part in parts)
                {
                    double l,t,r,b;
                    if(split)
                    {
                        part.OutputBoundingBox(out var lo,out var hi);
                        l=lo.x;t=lo.y;r=hi.x;b=hi.y;
                    }
                    else
                    {
                        var bounds=svg?.Bounds??path!.Bounds;
                        l=bounds.Left;t=bounds.Top;r=bounds.Right;b=bounds.Bottom;
                    }
                    plans.Add(new(part,Math.Floor(l-wanted),Math.Floor(t-wanted),
                        Math.Ceiling(r+wanted)+1,Math.Ceiling(b+wanted)+1));
                }
                bool local=plans.All(p=>p.Fits)&&plans.Sum(p=>p.Samples)<=MaximumSamples;
                if(!local)
                    plans=plans.Select(p=>p.Clip(view.Left,view.Top,view.Right,view.Bottom)).ToList();
                plans.RemoveAll(p=>p.Right<=p.Left||p.Bottom<=p.Top);
                if(plans.Sum(p=>p.Samples)>MaximumSamples)
                    throw new InvalidOperationException("Typography field exceeds 8 Mi samples; reduce canvas or aura.");
                PartitionMilliseconds=timer.Elapsed.TotalMilliseconds;
                timer.Restart();
                var computedRegions=new List<FieldRegion>(plans.Count);
                if(usePreparedFill && interpretation==PathInterpretation.Silhouette && preparedFill is null && plans.Count>0)
                {
                    var prepare=Stopwatch.StartNew();
                    preparedFill=svg is null?new PreparedFill(path!):
                        new PreparedFill(svg.Elements.Where(e=>e.Filled).Select(e=>e.Path));
                    FillPreparationMilliseconds=prepare.Elapsed.TotalMilliseconds;
                    FillPreparationBuilds++;
                }
                foreach(var plan in plans)
                {
                    int left=(int)plan.Left,top=(int)plan.Top,fw=checked((int)(plan.Right-plan.Left)),
                        fh=checked((int)(plan.Bottom-plan.Top));
                    var stage=Stopwatch.StartNew();
                    double[,] computed;
                    if(instrument)
                    {
                        computed=plan.Geometry.ComputeDistances(fw,fh,left,top,out var stats);
                        ScanStatistics+=stats;
                    }
                    else computed=plan.Geometry.ComputeDistances(fw,fh,left,top);
                    NearestMilliseconds+=stage.Elapsed.TotalMilliseconds;stage.Restart();
                    // The prepared classifier borrows the entire original fill
                    // geometry, independent of detail and spatial partitions.
                    if(interpretation==PathInterpretation.Silhouette && usePreparedFill)
                    {
                        FillStatistics+=preparedFill!.ClassifyRows(left,top,fw,fh,(j,inside)=>
                        {
                            for(int i=0;i<fw;i++)
                            {
                                double d=Math.Abs(computed[j,i])/scale;
                                computed[j,i]=inside[i]!=0?d:-d;
                            }
                        });
                    }
                    else
                    {
                        for(int j=0;j<fh;j++)for(int i=0;i<fw;i++)
                        {
                            double d=Math.Abs(computed[j,i])/scale;
                            bool inside=interpretation==PathInterpretation.Silhouette &&
                                (svg?.Contains(left+i,top+j)??path!.Contains(left+i,top+j));
                            computed[j,i]=inside?d:-d;
                        }
                    }
                    if(interpretation==PathInterpretation.Silhouette)FillMilliseconds+=stage.Elapsed.TotalMilliseconds;
                    computedRegions.Add(new(left,top,computed));
                }
                regions=computedRegions.ToArray();margin=wanted;partitioned=split;fieldInterpretation=interpretation;
                localCoverage=local;coverage=view;FieldBuilds++;field=timer.Elapsed.TotalMilliseconds;
            }
            else cacheHit=true;
        }
        timer.Restart();
        var output=new FEisel(w,h);
        output.Fill((i,j)=>
        {
            var background=preview?default:source.m[j,i];
            if(expanded is null)return background;
            return Composite(background,palette.Evaluate(DistanceAt(i-x,j-y)/settings.PaletteScale),settings.Opacity);
        });
        Milliseconds=(acquire,expand,field,timer.Elapsed.TotalMilliseconds);
        Diagnostics=new(preview,settings.GeometricDetail,PrimitiveCount,RegionCount,FieldSamples,field,cacheHit,settings.Svg is null?PathGeometrySource.Typography:PathGeometrySource.Svg,interpretation,settings.PaletteScale,NearestMilliseconds,FillPreparationMilliseconds,FillMilliseconds,FillStatistics.ReferenceQueries);
        return output;
    }
    // Glyph outlines normally close explicitly. Implicitly closed/open paths
    // retain the original unsplit evaluation rather than assuming independence.
    private static bool ClosedChains(PathAdapter geometry)
    {
        Pnt2D_d start=default, end=default;
        bool active=false;
        for(int i=0;i<geometry.pathIndex;i++)
        {
            var p=geometry.path[i];
            if(p.type!=PathAdapter.dPathEntry.EType.Line)return false;
            if(!active||!p.A.Equals(end))
            {
                if(active&&!start.Equals(end))return false;
                start=p.A;active=true;
            }
            end=p.B;
        }
        return !active||start.Equals(end);
    }

    private double DistanceAt(int x,int y)
    {
        if(regions is not null)
            foreach(var region in regions)
            {
                long ix=(long)x-region.X,iy=(long)y-region.Y;
                if(ix>=0&&iy>=0&&ix<region.Distances.GetLength(1)&&iy<region.Distances.GetLength(0))
                    return region.Distances[(int)iy,(int)ix];
            }
        // Out of coverage all finite treatments are transparent, and for a
        // visible held lower endpoint only that constant endpoint contributes.
        return double.NegativeInfinity;
    }

    // Specimen-only measurement. Production fuses these passes; this temporary
    // double grid isolates the cost of each stage without changing that policy.
    internal (double Palette,double Composition) MeasureSeparateStages(FEisel source,TypesetSettings settings)
    {
        if(!Nullable.Equals(key,(GeometryKey(settings),source.Width,source.Height,1d))||expandedDetail!=settings.GeometricDetail)
            throw new InvalidOperationException("Measure after rendering this full-resolution geometry.");
        int x=(int)Math.Round(settings.X*source.Width),y=(int)Math.Round(settings.Y*source.Height);
        var colors=new rgba_d[source.Height,source.Width];
        var palette=settings.Palette.Resolved;
        var timer=Stopwatch.StartNew();
        for(int j=0;j<source.Height;j++)for(int i=0;i<source.Width;i++)
            colors[j,i]=expanded is null?default:palette.Evaluate(DistanceAt(i-x,j-y)/settings.PaletteScale);
        double treatment=timer.Elapsed.TotalMilliseconds;
        var output=new FEisel(source.Width,source.Height);
        timer.Restart();
        for(int j=0;j<source.Height;j++)for(int i=0;i<source.Width;i++)
            output.m[j,i]=Composite(source.m[j,i],colors[j,i],settings.Opacity);
        return(treatment,timer.Elapsed.TotalMilliseconds);
    }

    internal static rgba_f Composite(rgba_f background,rgba_d color,double opacity)
    {
        double a=color.a*opacity;
        if(a==0)return background;
        double b=background.a*(1-a),alpha=a+b;
        if(alpha==0)return default;
        return new((float)((color.r*a+background.r*b)/alpha),(float)((color.g*a+background.g*b)/alpha),
            (float)((color.b*a+background.b*b)/alpha),(float)alpha);
    }

    internal static SKPath Acquire(Typography s,int width,int height,double scale)
    {
        var renderer=new AnsiSkiaRenderer{FontFamily=s.Family,FontSize=(float)s.Size};
        var fonts=new Dictionary<SKTypeface,SKFont>();
        var result=new SKPath{FillType=SKPathFillType.Winding};
        try
        {
            SKFont Font(SKTypeface face)
            {
                if(!fonts.TryGetValue(face,out var f))
                    fonts.Add(face,f=new SKFont(face,(float)s.Size){Embolden=s.Style is TextStyle.Bold or TextStyle.BoldItalic,
                        SkewX=s.Style is TextStyle.Italic or TextStyle.BoldItalic?-.25f:0});
                return f;
            }
            var baseFont=Font(renderer.GetTypeface(s.Family));
            renderer.FontFamily=baseFont.Typeface.FamilyName;
            var metrics=baseFont.Metrics;
            float baseline=-metrics.Ascent, lineHeight=(float)((metrics.Descent-metrics.Ascent+metrics.Leading)*s.LineSpacing);
            var lines=s.Text.Replace("\r\n","\n").Replace('\r','\n').Split('\n');
            var advances=new float[lines.Length];
            var glyphs=new List<(string Text,SKFont Font)>[lines.Length];
            for(int j=0;j<lines.Length;j++)
            {
                glyphs[j]=lines[j].EnumerateRunes().Select(r=>r.ToString()).Select(g=>(g,Font(renderer.TypefaceForGlyph(g)))).ToList();
                advances[j]=glyphs[j].Sum(g=>g.Font.MeasureText(g.Text))+
                    (float)(Math.Max(0,glyphs[j].Count-1)*s.LetterSpacing);
            }
            float blockWidth=Math.Max(0,advances.Max()),blockHeight=baseline+metrics.Descent+(lines.Length-1)*lineHeight;
            for(int j=0;j<lines.Length;j++)
            {
                float x=s.Alignment switch{TextAlignment.Center=>(blockWidth-advances[j])/2,TextAlignment.Right=>blockWidth-advances[j],_=>0};
                foreach(var glyph in glyphs[j])
                {
                    using var p=glyph.Font.GetTextPath(glyph.Text,new SKPoint(x,baseline+j*lineHeight));
                    if(p is not null&&!p.IsEmpty)result.AddPath(p);
                    x+=glyph.Font.MeasureText(glyph.Text)+(float)s.LetterSpacing;
                }
            }
            if(s.Anchor==TextAnchor.Center)result.Transform(SKMatrix.CreateTranslation(-blockWidth/2,-blockHeight/2));
            double fitting=s.Fit?Math.Min(1,Math.Min(width*.8/Math.Max(1,blockWidth),height*.8/Math.Max(1,blockHeight))):1;
            result.Transform(SKMatrix.CreateScale((float)(scale*fitting),(float)(scale*fitting)));
            result.Transform(SKMatrix.CreateRotationDegrees((float)s.Rotation));
            return result;
        }
        catch{result.Dispose();throw;}
        finally
        {
            foreach(var f in fonts.Values)f.Dispose();
            foreach(var face in renderer.TypefaceCache.Values.Distinct())face.Dispose();
        }
    }
    internal static SvgPathGeometry AcquireSvg(SvgSettings settings,int width,int height,double previewScale)
    {
        using var source=SvgPathGeometry.Parse(settings.Markup);
        var bounds=source.ReferenceBounds;
        double factor=settings.Size*Math.Min(width,height)*previewScale/Math.Max(bounds.Width,bounds.Height);
        if(!double.IsFinite(factor)||factor<=0)throw new ArgumentOutOfRangeException(nameof(settings.Size));
        float x=settings.Anchor==TextAnchor.Center?bounds.MidX:bounds.Left;
        float y=settings.Anchor==TextAnchor.Center?bounds.MidY:bounds.Top;
        var placement=SKMatrix.Concat(SKMatrix.CreateRotationDegrees((float)settings.Rotation),
            SKMatrix.Concat(SKMatrix.CreateScale((float)factor,(float)factor),SKMatrix.CreateTranslation(-x,-y)));
        return source.Transformed(placement);
    }
    public void Dispose(){preparedFill=null;path?.Dispose();path=null;svg?.Dispose();svg=null;raw=expanded=null;regions=null;key=null;expandedDetail=null;Diagnostics=null;}
}
