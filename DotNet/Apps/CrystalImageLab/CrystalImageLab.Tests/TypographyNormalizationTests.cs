using CrystalImageLab.Operations;
using NewLib;
using Xunit;

namespace CrystalImageLab.Tests;

public class TypographyNormalizationTests
{
    private static PaletteDefinition Treatment(double extent,PaletteBoundary lower,double endpointAlpha) =>
        new([new(-extent,new(.2,.5,2,endpointAlpha)),new(0,new(1.5,.4,.7,.6)),
            new(6,new(.4,.8,-.1,.8))],-extent,6,lower);
    [Theory]
    [InlineData(PaletteBoundary.Transparent,0,5,true)]
    [InlineData(PaletteBoundary.Transparent,.4,5,true)]
    [InlineData(PaletteBoundary.Hold,0,5,true)]
    [InlineData(PaletteBoundary.Hold,.2,5,false)]
    [InlineData(PaletteBoundary.Transparent,0,95,false)]
    public void LocalRegionsMatchCombinedField(PaletteBoundary lower,double alpha,double extent,bool split)
    {
        using var op=new TypesetOperation();
        using var normalized=new TypographyFieldCache();
        using var baseline=new TypographyFieldCache(false);
        var source=new FEisel(220,240);source.Fill(new rgba_f(.2f,1.4f,-.1f,.35f));
        var settings=op.Settings with{Typography=op.Settings.Typography with
            {Text="O\n\nO",Size=44,Fit=false,LineSpacing=1.2},
            Palette=Treatment(extent,lower,alpha),Opacity=.7};
        var actual=normalized.Render(source,settings,false);
        var expected=baseline.Render(source,settings,false);
        if(split)
        {
            Assert.True(normalized.RegionCount>1);
            Assert.True(normalized.FieldSamples<baseline.FieldSamples);
        }
        else Assert.Equal(1,normalized.RegionCount);
        EqualImages(expected,actual);
        Assert.Equal(.35f,source.m[0,0].a);
    }

    [Fact]
    public void ChangingExtentAndBoundaryReusesOnlyAdequateCoverage()
    {
        using var op=new TypesetOperation();using var cache=new TypographyFieldCache();
        var source=new FEisel(220,240);
        var settings=op.Settings with{Typography=op.Settings.Typography with
            {Text="O\n\nO",Size=44,Fit=false,LineSpacing=1.2},
            Palette=Treatment(7,PaletteBoundary.Transparent,0)};
        cache.Render(source,settings,false);
        Assert.True(cache.RegionCount>1);
        cache.Render(source,settings with{X=.7,Palette=Treatment(4,PaletteBoundary.Hold,0)},false);
        Assert.Equal(1,cache.FieldBuilds);
        var held=settings with{Palette=Treatment(4,PaletteBoundary.Hold,.2)};
        var actual=cache.Render(source,held,false);
        Assert.Equal(2,cache.FieldBuilds);Assert.Equal(1,cache.RegionCount);
        using var baseline=new TypographyFieldCache(false);
        EqualImages(baseline.Render(source,held,false),actual);
        cache.Render(source,settings with{Palette=Treatment(75,PaletteBoundary.Transparent,0)},false);
        Assert.Equal(3,cache.FieldBuilds);Assert.Equal(1,cache.GeometryBuilds);
        Assert.Null(TypographyFieldCache.ExteriorInfluence(held.Palette.Resolved));
        Assert.Equal(7,TypographyFieldCache.ExteriorInfluence(settings.Palette.Resolved));
    }

    [Fact]
    public void ClippedHugeAuraRecomputesWhenPlacementMoves()
    {
        using var op=new TypesetOperation();using var cache=new TypographyFieldCache();
        using var baseline=new TypographyFieldCache(false);
        var source=new FEisel(100,80);
        var settings=op.Settings with{Typography=op.Settings.Typography with
            {Text="O",Size=30,Fit=false},Palette=Treatment(1e8,PaletteBoundary.Transparent,0)};
        EqualImages(baseline.Render(source,settings,false),cache.Render(source,settings,false));
        Assert.Equal(8000,cache.FieldSamples);
        var moved=settings with{X=.8,Y=.1};
        EqualImages(baseline.Render(source,moved,false),cache.Render(source,moved,false));
        Assert.Equal(2,cache.FieldBuilds);Assert.Equal(1,cache.GeometryBuilds);
        Assert.Equal(8000,cache.FieldSamples);
    }

    private static void EqualImages(FEisel expected,FEisel actual)
    {
        for(int y=0;y<actual.Height;y++)for(int x=0;x<actual.Width;x++)
        {
            var a=expected.m[y,x];var b=actual.m[y,x];
            Assert.InRange(Math.Abs(a.r-b.r),0,2e-5);
            Assert.InRange(Math.Abs(a.g-b.g),0,2e-5);
            Assert.InRange(Math.Abs(a.b-b.b),0,2e-5);
            Assert.InRange(Math.Abs(a.a-b.a),0,2e-5);
        }
    }
}
