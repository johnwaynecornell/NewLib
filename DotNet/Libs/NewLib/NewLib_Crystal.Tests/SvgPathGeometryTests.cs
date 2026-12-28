using NewLib_Skia;
using Xunit;

namespace NewLib_Crystal.Tests;

public class SvgPathGeometryTests
{
    private static string Svg(string body)=>"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 100 100'>"+body+"</svg>";
    [Fact]
    public void BasicShapesAndViewBox()
    {
        using var svg=SvgPathGeometry.Parse(Svg("""
            <rect x='1' y='2' width='10' height='20' rx='2'/>
            <circle cx='30' cy='30' r='5'/>
            <ellipse cx='50' cy='50' rx='4' ry='6'/>
            <line x1='4' y1='1' x2='10' y2='4'/>
            <polygon points='60,60 75,60 75,75'/>
            <polyline points='9,90 90,90 90,99' fill='none'/>
            <path d='M10 10 Q20 40 30 10 C45 0 50 30 60 10'/>
            """));
        Assert.Equal(7,svg.Elements.Count);
        Assert.Equal(100,svg.ReferenceBounds.Width);
        Assert.True(svg.Contains(30,30));
        Assert.True(svg.Contains(50,50));
        Assert.False(svg.Contains(0,0));
        var open=SkiaPathAdapter.Convert(svg.Elements[5].Path);
        Assert.Equal(2,open.pathIndex);
        var curve=SkiaPathAdapter.Convert(svg.Elements[6].Path).Expand(.1,null);
        Assert.True(curve.pathIndex>2);
    }

    [Fact]
    public void TransformsComposeInSvgOrder()
    {
        using var svg=SvgPathGeometry.Parse(Svg("""
            <g transform='translate(20 10) scale(2)'>
              <g transform='rotate(90)'><rect x='1' y='2' width='3' height='4'/></g>
            </g>
            """));
        Assert.Equal(8d,(double)svg.Bounds.Left,4);
        Assert.Equal(16d,(double)svg.Bounds.Right,4);
        Assert.Equal(12d,(double)svg.Bounds.Top,4);
        Assert.Equal(18d,(double)svg.Bounds.Bottom,4);
        Assert.True(svg.Contains(12,15));
    }

    [Fact]
    public void SeparateElementFillRulesDoNotCancelEachOther()
    {
        using var svg=SvgPathGeometry.Parse(Svg("""
            <path fill-rule='evenodd' d='M0 0 H40 V40 H0 Z M10 10 H30 V30 H10 Z'/>
            <path fill-rule='nonzero' d='M50 0 H90 V40 H50 Z M60 10 H80 V30 H60 Z'/>
            <rect x='15' y='15' width='10' height='10'/>
            <path d='M35 35 V45 H45 V35 Z'/>
            <rect x='80' y='80' width='10' height='10' fill='none'/>
            """));
        Assert.True(svg.Contains(5,5));
        Assert.False(svg.Contains(12,12));
        Assert.True(svg.Contains(20,20)); // independently filled element inside hole
        Assert.True(svg.Contains(70,20)); // winding with same-direction nested contour
        Assert.True(svg.Contains(37,37)); // overlap, opposite contour direction
        Assert.False(svg.Contains(85,85));
    }

    [Theory]
    [InlineData("<svg><path d='?' /></svg>")]
    [InlineData("<svg><path d='M1 2 L' /></svg>")]
    [InlineData("<svg><circle r='NaN'/></svg>")]
    [InlineData("<svg><rect width='2' height='2' transform='scale(1e100)'/></svg>")]
    [InlineData("<svg><image href='https://example.com/a.png'/></svg>")]
    [InlineData("<svg><use href='#a'/></svg>")]
    [InlineData("<svg><script>bad</script></svg>")]
    [InlineData("<svg><path d='M0 0 L1 1' fill='url(#paint)'/></svg>")]
    [InlineData("<!DOCTYPE svg [<!ENTITY x SYSTEM 'file:///etc/passwd'>]><svg>&x;</svg>")]
    [InlineData("<?xml-stylesheet href='https://example.com/style.css'?><svg><circle r='3'/></svg>")]
    [InlineData("<svg viewBox='0 0 0 0'><circle r='2'/></svg>")]
    [InlineData("<svg><g><rect width='3' height='3'/></svg>")]
    public void RejectsUnsupportedAndMalformed(string markup)
        => Assert.ThrowsAny<ArgumentException>(()=>SvgPathGeometry.Parse(markup));

    [Fact]
    public void RejectsComplexity()
    {
        Assert.Throws<ArgumentException>(()=>SvgPathGeometry.Parse(Svg(string.Concat(Enumerable.Repeat("<circle r='1'/>",SvgPathGeometry.MaximumElements)))));
        Assert.Throws<ArgumentException>(()=>SvgPathGeometry.Parse(Svg(string.Concat(Enumerable.Repeat("<g>",26))+"<circle r='1'/>"+string.Concat(Enumerable.Repeat("</g>",26)))));
        Assert.Throws<ArgumentException>(()=>SvgPathGeometry.Parse(Svg("<polyline points='"+string.Concat(Enumerable.Repeat("1,2 ",SvgPathGeometry.MaximumPoints+1))+"'/>")));
    }

    [Fact]
    public void TransformedGeometryOwnsPathsIndependently()
    {
        var original=SvgPathGeometry.Parse(Svg("<circle cx='10' cy='10' r='5'/>"));
        using var moved=original.Transformed(SkiaSharp.SKMatrix.CreateTranslation(20,20));
        original.Dispose();
        Assert.True(moved.Contains(30,30));Assert.False(moved.Contains(10,10));
    }

    [Fact]
    public void ExpandedPrimitiveBudgetRejectsWithoutReturningPartialGeometry()
    {
        using var svg=SvgPathGeometry.Parse(Svg("<path d='M0 0 C0 100 100 100 100 0'/>"));
        var raw=SkiaPathAdapter.Convert(svg.Elements[0].Path);
        Assert.Throws<InvalidOperationException>(()=>raw.Expand(.01,null,2));
        Assert.False(raw.IsExpanded);
        var expanded=raw.Expand(.01,null,10000);
        Assert.True(expanded.IsExpanded);
        Assert.Throws<InvalidOperationException>(()=>expanded.Expand(.01,null,2));
    }
}
