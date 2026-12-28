using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using SkiaSharp;

namespace NewLib_Skia;

/// <summary>Owned SVG contour geometry, not a paint renderer. Independent element
/// paths preserve their original fill rules. No resource resolver is involved.</summary>
public sealed class SvgPathGeometry : IDisposable
{
    public const int MaximumCharacters = 262144;
    public const int MaximumElements = 512;
    public const int MaximumPoints = 16000;
    private const double CoordinateLimit = 1e7;
    private const string SvgNamespace = "http://www.w3.org/2000/svg";
    private static readonly Regex Number = new(@"[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?", RegexOptions.CultureInvariant);
    private static readonly Regex Transform = new(@"([A-Za-z]+)\s*\(([^()]*)\)", RegexOptions.CultureInvariant);
    private readonly List<(SKPath Path, bool Filled)> elements = [];
    private bool disposed;

    /// <summary>Borrowed paths, valid until disposal. Do not mutate.</summary>
    public IReadOnlyList<(SKPath Path, bool Filled)> Elements => elements.AsReadOnly();
    public SKRect Bounds { get; private set; }
    /// <summary>Authored viewBox or geometry bounds. No viewport clipping is implied.</summary>
    public SKRect ReferenceBounds { get; private set; }
    private SvgPathGeometry() { }

    public static SvgPathGeometry Parse(string markup)
    {
        ArgumentNullException.ThrowIfNull(markup);
        if (markup.Length > MaximumCharacters) throw Error("SVG exceeds the character limit.");
        var result = new SvgPathGeometry();
        try
        {
            using var reader = XmlReader.Create(new StringReader(markup), new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null,
                MaxCharactersInDocument = MaximumCharacters, MaxCharactersFromEntities = 0
            });
            // Limit depth before materializing the tree to avoid deep XML recursion.
            using var check = XmlReader.Create(new StringReader(markup), new XmlReaderSettings
            { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = MaximumCharacters });
            int nodes = 0;
            while (check.Read())
                if (check.NodeType == XmlNodeType.Element &&
                    (++nodes > MaximumElements || check.Depth > 24))
                    throw Error("SVG exceeds the element or nesting limit.");
                else if (check.NodeType == XmlNodeType.ProcessingInstruction)
                    throw Error("SVG processing instructions are unsupported.");
            var root = XDocument.Load(reader).Root ?? throw Error("Missing SVG root.");
            if (root.Name.LocalName != "svg" || !AllowedNamespace(root)) throw Error("Expected an svg root element.");
            int points = 0;
            Visit(root, Affine.Identity, true, SKPathFillType.Winding, true);
            if (result.elements.Count == 0) throw Error("SVG has no drawable contours.");
            var bounds = result.elements[0].Path.Bounds;
            foreach (var (p, _) in result.elements.Skip(1))
                bounds = new(Math.Min(bounds.Left,p.Bounds.Left),Math.Min(bounds.Top,p.Bounds.Top),
                    Math.Max(bounds.Right,p.Bounds.Right),Math.Max(bounds.Bottom,p.Bounds.Bottom));
            result.Bounds = bounds;
            var viewBox = Attr(root,"viewBox");
            if (viewBox is not null)
            {
                var v = Numbers(viewBox);
                if (v.Length != 4 || v[2] <= 0 || v[3] <= 0) throw Error("viewBox requires x y positive-width positive-height.");
                result.ReferenceBounds = Rect(v[0],v[1],v[2],v[3]);
            }
            else result.ReferenceBounds = bounds;
            if (Math.Max(result.ReferenceBounds.Width,result.ReferenceBounds.Height) <= 0)
                throw Error("SVG has no nonzero geometric extent.");
            return result;

            void Visit(XElement e, Affine parent, bool inheritedFill, SKPathFillType inheritedRule, bool isRoot = false)
            {
                if (!AllowedNamespace(e)) throw Error("Foreign XML elements are unsupported.");
                string kind = e.Name.LocalName;
                string extra = kind switch
                {
                    "svg" when isRoot => "viewBox width height version preserveAspectRatio",
                    "g" => "",
                    "path" => "d",
                    "rect" => "x y width height rx ry",
                    "circle" => "cx cy r",
                    "ellipse" => "cx cy rx ry",
                    "line" => "x1 y1 x2 y2",
                    "polygon" or "polyline" => "points",
                    "title" or "desc" => "",
                    _ => throw Error($"Unsupported SVG element: {kind}.")
                };
                var allowed = ("id transform fill fill-rule stroke stroke-width stroke-linecap stroke-linejoin stroke-miterlimit opacity fill-opacity stroke-opacity " + extra).Split(' ',StringSplitOptions.RemoveEmptyEntries);
                foreach (var a in e.Attributes())
                {
                    if (a.IsNamespaceDeclaration) continue;
                    if (a.Name.NamespaceName.Length != 0 || !allowed.Contains(a.Name.LocalName))
                        throw Error($"Unsupported SVG attribute: {a.Name}.");
                    if (a.Value.Contains("url(",StringComparison.OrdinalIgnoreCase))
                        throw Error("SVG resource references are unsupported.");
                }
                if (kind is "title" or "desc")
                {
                    if (e.HasElements) throw Error("SVG descriptions cannot contain elements.");
                    return;
                }
                if (e.Nodes().OfType<XText>().Any(t=>!string.IsNullOrWhiteSpace(t.Value)))
                    throw Error("Unexpected SVG text content.");
                bool filled = Attr(e,"fill") is { } fill ? fill != "none" : inheritedFill;
                var rule = Attr(e,"fill-rule") switch
                {
                    null or "inherit" => inheritedRule,
                    "nonzero" => SKPathFillType.Winding,
                    "evenodd" => SKPathFillType.EvenOdd,
                    _ => throw Error("Unsupported fill-rule.")
                };
                if (Attr(e,"fill") == "inherit") filled = inheritedFill;
                var matrix = parent * ParseTransform(Attr(e,"transform"));
                if (kind is "svg" or "g")
                {
                    if (isRoot)
                    {
                        foreach (string name in new[]{"width","height"})
                            if (Attr(e,name) is { } value && Scalar(value.EndsWith("px",StringComparison.Ordinal)?value[..^2]:value)<=0)
                                throw Error("SVG dimensions must be positive numbers or px.");
                        if (Attr(e,"preserveAspectRatio") is { } aspect && aspect.Trim() is not ("xMidYMid" or "xMidYMid meet"))
                            throw Error("Only centered aspect-preserving viewBox normalization is supported.");
                    }
                    foreach (var child in e.Elements()) Visit(child,matrix,filled,rule);
                    return;
                }
                if (e.HasElements) throw Error("Shape elements cannot contain children.");
                SKPath p = new();
                try
                {
                    double N(string name,double fallback=0) => Attr(e,name) is {} s ? Scalar(s) : fallback;
                    float F(string name) => (float)N(name);
                    void Positive(params double[] values)
                    {
                        if(values.Any(v=>v<=0)) throw Error($"{kind} dimensions must be positive.");
                    }
                    switch (kind)
                    {
                        case "path":
                            p.Dispose();
                            p = SKPath.ParseSvgPathData(Attr(e,"d") ?? throw Error("Missing path data.")) ?? throw Error("Invalid SVG path data.");
                            break;
                        case "rect":
                            double w=N("width"),h=N("height"); Positive(w,h);
                            double rx=N("rx",N("ry")), ry=N("ry",rx);
                            if(rx<0||ry<0) throw Error("Rounded rectangle radii cannot be negative.");
                            var box=Rect(N("x"),N("y"),w,h);
                            if(rx==0||ry==0)p.AddRect(box);
                            else p.AddRoundRect(box,(float)Math.Min(rx,w/2),(float)Math.Min(ry,h/2));
                            break;
                        case "circle":
                            double r=N("r"); Positive(r); p.AddCircle(F("cx"),F("cy"),(float)r); break;
                        case "ellipse":
                            double ex=N("rx"),ey=N("ry"); Positive(ex,ey);
                            p.AddOval(Rect(N("cx")-ex,N("cy")-ey,2*ex,2*ey)); break;
                        case "line": p.MoveTo(F("x1"),F("y1"));p.LineTo(F("x2"),F("y2"));break;
                        case "polygon": case "polyline":
                            var xy=Numbers(Attr(e,"points")??"");
                            if(xy.Length<4||xy.Length%2!=0)throw Error("Invalid polygon/polyline point list.");
                            p.MoveTo((float)xy[0],(float)xy[1]);
                            for(int i=2;i<xy.Length;i+=2)p.LineTo((float)xy[i],(float)xy[i+1]);
                            if(kind=="polygon")p.Close();
                            break;
                    }
                    p.FillType=rule;
                    p.Transform(matrix.ToSkia());
                    points=checked(points+p.PointCount);
                    if(points>MaximumPoints)throw Error("SVG exceeds the point limit.");
                    foreach(var point in p.Points)
                        if(!Valid(point.X)||!Valid(point.Y))throw Error("SVG coordinates exceed finite geometry limits.");
                    if(p.PointCount<2)throw Error("SVG shape has no drawable contour.");
                    result.elements.Add((p,filled));
                    p=null!;
                }
                finally {p?.Dispose();}
            }
        }
        catch (XmlException ex) { result.Dispose(); throw Error("Invalid SVG XML: "+ex.Message); }
        catch { result.Dispose(); throw; }
    }

    private static bool AllowedNamespace(XElement e) => e.Name.NamespaceName is "" or SvgNamespace;
    private static string? Attr(XElement e,string name) => (string?)e.Attribute(name);
    private static ArgumentException Error(string message) => new(message);
    private static bool Valid(double v) => double.IsFinite(v)&&Math.Abs(v)<=CoordinateLimit;
    private static float Checked(double v) => Valid(v)?(float)v:throw Error("SVG numeric or transform limit exceeded.");
    private static SKRect Rect(double x,double y,double w,double h) => new(Checked(x),Checked(y),Checked(x+w),Checked(y+h));
    private static double Scalar(string s)
    {
        if(!double.TryParse(s,NumberStyles.Float,CultureInfo.InvariantCulture,out double v)||!Valid(v))
            throw Error("Invalid or out-of-range SVG number.");
        return v;
    }
    private static bool Separator(string s) => s.All(c=>char.IsWhiteSpace(c)||c==',');
    private static double[] Numbers(string s)
    {
        var list=new List<double>();int end=0;
        foreach(Match match in Number.Matches(s))
        {
            if(!Separator(s[end..match.Index]))throw Error("Invalid SVG number list.");
            list.Add(Scalar(match.Value));end=match.Index+match.Length;
            if(list.Count>2*MaximumPoints)throw Error("SVG number list exceeds limit.");
        }
        if(!Separator(s[end..]))throw Error("Invalid SVG number list.");
        return list.ToArray();
    }

    private readonly record struct Affine(double A,double B,double C,double D,double E,double F)
    {
        internal static Affine Identity => new(1,0,0,1,0,0);
        public static Affine operator *(Affine l,Affine r) => new(
            l.A*r.A+l.C*r.B,l.B*r.A+l.D*r.B,l.A*r.C+l.C*r.D,l.B*r.C+l.D*r.D,
            l.A*r.E+l.C*r.F+l.E,l.B*r.E+l.D*r.F+l.F);
        internal SKMatrix ToSkia() => new(Checked(A),Checked(C),Checked(E),Checked(B),Checked(D),Checked(F),0,0,1);
        internal static Affine Translation(double x,double y)=>new(1,0,0,1,x,y);
    }
    private static Affine ParseTransform(string? s)
    {
        var result=Affine.Identity;
        if(s is null)return result;
        int end=0,count=0;
        foreach(Match match in Transform.Matches(s))
        {
            if(++count>64||!Separator(s[end..match.Index]))throw Error("Invalid SVG transform list.");
            double[] v=Numbers(match.Groups[2].Value);
            double Angle()=>v[0]*Math.PI/180;
            var operation=match.Groups[1].Value switch
            {
                "matrix" when v.Length==6=>new Affine(v[0],v[1],v[2],v[3],v[4],v[5]),
                "translate" when v.Length is 1 or 2=>Affine.Translation(v[0],v.Length==2?v[1]:0),
                "scale" when v.Length is 1 or 2=>new Affine(v[0],0,0,v.Length==2?v[1]:v[0],0,0),
                "rotate" when v.Length is 1 or 3=>Affine.Translation(v.Length==3?v[1]:0,v.Length==3?v[2]:0)
                    *new Affine(Math.Cos(Angle()),Math.Sin(Angle()),-Math.Sin(Angle()),Math.Cos(Angle()),0,0)
                    *Affine.Translation(v.Length==3?-v[1]:0,v.Length==3?-v[2]:0),
                "skewX" when v.Length==1=>new Affine(1,0,Math.Tan(Angle()),1,0,0),
                "skewY" when v.Length==1=>new Affine(1,Math.Tan(Angle()),0,1,0,0),
                _=>throw Error("Unsupported or malformed SVG transform.")
            };
            result*=operation; result.ToSkia();end=match.Index+match.Length;
        }
        if(!Separator(s[end..]))throw Error("Invalid SVG transform list.");
        return result;
    }

    /// <summary>Apply a caller-supplied placement to independent paths while retaining fill rules.</summary>
    public SvgPathGeometry Transformed(SKMatrix matrix)
    {
        var result=new SvgPathGeometry();
        try
        {
            foreach(var (path,filled) in elements)
            {
                var copy=new SKPath(path);
                result.elements.Add((copy,filled));
                copy.Transform(matrix);
                foreach(var point in copy.Points)
                    if(!Valid(point.X)||!Valid(point.Y))throw Error("Placed SVG coordinates exceed finite geometry limits.");
            }
            result.Bounds=matrix.MapRect(Bounds);
            result.ReferenceBounds=matrix.MapRect(ReferenceBounds);
            return result;
        }
        catch {result.Dispose();throw;}
    }

    public bool Contains(float x,float y)
    {
        foreach(var (path,filled) in elements)
            if(filled&&path.Contains(x,y))return true;
        return false;
    }
    public void Dispose()
    {
        if(disposed)return;disposed=true;
        foreach(var (p,_) in elements)p.Dispose();
        elements.Clear();
    }
}
