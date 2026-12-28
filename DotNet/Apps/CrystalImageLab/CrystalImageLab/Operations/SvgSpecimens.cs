
namespace CrystalImageLab.Operations;

/// <summary>Original source markup; specimen selection is simply a parameter write.</summary>
internal static class SvgSpecimens
{
    internal sealed record Specimen(string Name,string Markup,bool Open=false);
    private static string Svg(string content)=>$"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 100 100\">\n{content}\n</svg>";
    internal static IReadOnlyList<Specimen> All {get;}=new Specimen[]
    {
        new("Radial rosette",Svg("<g fill-rule=\"evenodd\"><path d=\"M50 6 C68 6 72 27 63 36 C85 23 97 44 88 60 C81 73 64 68 61 65 C70 89 51 99 38 86 C29 78 33 67 35 63 C12 77 0 51 14 37 C22 29 34 34 37 37 C24 16 39 5 50 6 Z M50 32 A18 18 0 1 0 50 68 A18 18 0 1 0 50 32 Z\"/><circle cx=\"50\" cy=\"50\" r=\"7\"/></g>")),
        new("Compass star",Svg("<polygon points=\"50,5 56,35 79,21 65,44 95,50 65,56 79,79 56,65 50,95 44,65 21,79 35,56 5,50 35,44 21,21 44,35\"/>")),
        new("Crescent",Svg("<path d=\"M76 10 A45 45 0 1 0 76 90 C24 84 24 16 76 10 Z\"/><circle cx=\"76\" cy=\"50\" r=\"8\"/>")),
        new("Orbit",Svg("<g transform=\"rotate(-25 50 50)\"><ellipse cx=\"50\" cy=\"50\" rx=\"46\" ry=\"15\" fill=\"none\"/><ellipse cx=\"50\" cy=\"50\" rx=\"15\" ry=\"46\" fill=\"none\"/><circle cx=\"50\" cy=\"50\" r=\"10\"/></g>"),true),
        new("Ribbon knot",Svg("<path fill=\"none\" d=\"M50 12 C95 12 96 75 50 75 C4 75 5 12 50 12 C88 12 88 88 50 88 C12 88 12 12 50 12 Z\"/>"),true),
        new("Spiral",Svg(Spiral()),true),
        new("Botanical",Svg("<path d=\"M48 90 Q15 70 10 36 Q41 37 49 69 Q48 23 78 8 Q94 42 52 75 Q74 59 92 63 Q84 86 48 90 Z\"/><path d=\"M48 90 Q54 50 78 8 M49 75 Q27 50 10 36 M50 85 Q73 69 92 63\" fill=\"none\"/>")),
        new("Tidal wave",Svg("<path d=\"M3 57 C22 10 38 80 60 32 C73 7 85 25 97 45 C82 26 68 87 45 66 C27 48 16 77 3 57 Z\"/><path d=\"M4 75 Q25 89 45 78 T94 75\" fill=\"none\"/>")),
        new("Nested medallion",Svg("<path fill-rule=\"evenodd\" d=\"M6 6 H94 V94 H6 Z M17 17 H83 V83 H17 Z M31 31 H69 V69 H31 Z M40 40 H60 V60 H40 Z\"/><circle cx=\"50\" cy=\"50\" r=\"5\"/>")),
        new("Disjoint moons",Svg("<g transform=\"translate(5 5)\"><circle cx=\"10\" cy=\"10\" r=\"8\"/><circle cx=\"75\" cy=\"10\" r=\"12\"/><circle cx=\"15\" cy=\"73\" r=\"13\"/><circle cx=\"78\" cy=\"78\" r=\"7\"/></g>")),
        new("Crystal lattice",Svg("<g transform=\"translate(50 50)\"><rect x=\"-40\" y=\"-13\" width=\"80\" height=\"26\" rx=\"9\"/><rect x=\"-40\" y=\"-13\" width=\"80\" height=\"26\" rx=\"9\" transform=\"rotate(60)\"/><rect x=\"-40\" y=\"-13\" width=\"80\" height=\"26\" rx=\"9\" transform=\"rotate(120)\"/></g>")),
        new("Lissajous",Svg(Lissajous()),true)
    };

    private static string Spiral()
    {
        var points=Enumerable.Range(0,241).Select(i=>
        {
            double a=i*Math.PI*6/240,r=1+45*i/240d;
            return FormattableString.Invariant($"{50+r*Math.Cos(a):F3},{50+r*Math.Sin(a):F3}");
        });
        return "<polyline fill=\"none\" points=\""+string.Join(" ",points)+"\"/>";
    }
    private static string Lissajous()
    {
        var points=Enumerable.Range(0,361).Select(i=>
        {
            double a=i*Math.PI*2/360;
            return FormattableString.Invariant($"{50+43*Math.Sin(3*a+.2):F3},{50+43*Math.Sin(2*a):F3}");
        });
        return "<polyline fill=\"none\" points=\""+string.Join(" ",points)+"\"/>";
    }
}
