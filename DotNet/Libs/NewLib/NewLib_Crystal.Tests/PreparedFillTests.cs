using NewLib_Skia;
using SkiaSharp;
using Xunit;

namespace NewLib_Crystal.Tests;

public sealed class PreparedFillTests
{
    [Theory]
    [InlineData(SKPathFillType.Winding)]
    [InlineData(SKPathFillType.EvenOdd)]
    public void OriginalCurvesVerticesHolesAndImplicitClosure(SKPathFillType rule)
    {
        using var p=new SKPath{FillType=rule};
        p.MoveTo(-32,-20);p.LineTo(20,-20);p.LineTo(31,9);p.LineTo(-32,30);p.Close();
        p.AddRect(new(-15,-10,7,9),SKPathDirection.Clockwise);
        p.AddRect(new(-9,-5,3,5),SKPathDirection.CounterClockwise);
        p.MoveTo(2,1);p.QuadTo(35,-40,42,3);p.CubicTo(50,45,-22,49,2,1);p.Close();
        p.MoveTo(-25,18);p.ConicTo(0,-50,23,19,.35f); // implicit close
        p.MoveTo(-12,-12);p.LineTo(12,12);p.LineTo(-12,12);p.LineTo(12,-12);p.Close();
        p.MoveTo(1,1);p.LineTo(1,1);p.Close();
        Check(new PreparedFill(p),p.Contains,-65,-65,135,135);
        p.Transform(SKMatrix.CreateRotationDegrees(27));
        p.Transform(SKMatrix.CreateScale(.73f,1.23f));
        p.Transform(SKMatrix.CreateTranslation(.31f,-.67f));
        Check(new PreparedFill(p),p.Contains,-75,-75,150,150);
    }

    [Fact]
    public void MixedRuleIndependentElementsAndUnfilledPaths()
    {
        using var svg=SvgPathGeometry.Parse("""
            <svg viewBox="-50 -50 100 100">
              <path fill-rule="evenodd" d="M-40 -40 H40 V40 H-40 Z M-30 -30 H30 V30 H-30 Z"/>
              <ellipse cx="0" cy="0" rx="13" ry="21" transform="rotate(15)"/>
              <path d="M-10 -20 Q40 30 20 -15 C35 10 -40 35 -10 -20"/>
              <g fill="none"><circle cx="42" cy="42" r="6"/><path d="M-49 0 H49"/></g>
            </svg>
            """);
        var prepared=new PreparedFill(svg.Elements.Where(e=>e.Filled).Select(e=>e.Path));
        Check(prepared,svg.Contains,-55,-55,111,111);
        Check(prepared,svg.Contains,-33,-20,17,43); // clipped disjoint region
        Check(prepared,svg.Contains,39,39,10,10);
    }

    [Theory]
    [InlineData(SKPathFillType.InverseWinding)]
    [InlineData(SKPathFillType.InverseEvenOdd)]
    public void InverseAndExtremeGeometryFallback(SKPathFillType rule)
    {
        using var p=new SKPath{FillType=rule};
        p.AddCircle(0,0,10);
        var prepared=new PreparedFill(p);
        Assert.True(prepared.ReferenceOnly);
        var stats=Check(prepared,p.Contains,-20,-20,41,41);
        Assert.Equal(41L*41,stats.ReferenceQueries);
        p.FillType=SKPathFillType.Winding;
        p.Transform(SKMatrix.CreateTranslation(2_000_000,2_000_000));
        prepared=new PreparedFill(p);
        Assert.True(prepared.ReferenceOnly);
        Check(prepared,p.Contains,1_999_980,1_999_980,41,41);
    }

    [Theory]
    [InlineData(0.000001f)]
    [InlineData(100000f)]
    public void ExtremeConicWeightsUseReference(float weight)
    {
        using var p=new SKPath();
        p.MoveTo(-15,0);p.ConicTo(0,-20,15,0,weight);p.LineTo(0,20);p.Close();
        var prepared=new PreparedFill(p);
        Assert.True(prepared.ReferenceOnly);
        Check(prepared,p.Contains,-25,-25,51,51);
    }

    [Fact]
    public void ManyDeterministicSelfIntersectingCurves()
    {
        var rng=new Random(213);
        for(int test=0;test<24;test++)
        {
            using var p=new SKPath{FillType=test%2==0?SKPathFillType.Winding:SKPathFillType.EvenOdd};
            float V()=>rng.Next(-45,46)+(test%3==0?0:.23f);
            for(int contour=0;contour<5;contour++)
            {
                p.MoveTo(V(),V());
                p.LineTo(V(),V());
                p.QuadTo(V(),V(),V(),V());
                p.CubicTo(V(),V(),V(),V(),V(),V());
                p.ConicTo(V(),V(),V(),V(),.1f+(float)rng.NextDouble()*3);
                if(contour%2==0)p.Close();
            }
            Check(new PreparedFill(p),p.Contains,-50,-50,101,101);
        }
    }

    [Fact]
    public void SparseGeometryUsesFewQueriesAndNoAreaSizedMask()
    {
        using var p=new SKPath();
        p.AddRect(new(20,20,100,100));
        p.AddCircle(200,200,25);
        var prepared=new PreparedFill(p);
        var stats=Check(prepared,p.Contains,-20,-20,512,512);
        Assert.True(stats.ReferenceQueries<stats.Samples/8);
        Assert.True(stats.ScratchBytes+prepared.PreparedBytes<stats.Samples);
        var empty=new PreparedFill(Array.Empty<SKPath>());
        Assert.Equal(0,Check(empty,(_,_)=>false,0,0,20,20).ReferenceQueries);
    }

    private static PreparedFill.Statistics Check(PreparedFill prepared,Func<float,float,bool> reference,
        int left,int top,int width,int height)
        =>prepared.ClassifyRows(left,top,width,height,(j,row)=>
        {
            for(int i=0;i<width;i++)
            {
                bool expected=reference(left+i,top+j);
                Assert.True(expected==(row[i]!=0),$"Mismatch at ({left+i},{top+j}): reference={expected}, prepared={row[i]}");
            }
        });
}
