using CrystalImageLab.Operations;
using NewLib;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class PreparedFillIntegrationTests
{
    private static PaletteDefinition Contrast=>new([
        new(-10,new(.15,.5,1,0)),new(-.2,new(1,.15,.2,.8)),new(0,new(1,1,1,.5)),
        new(.2,new(.1,1,.3,.8)),new(12,new(.05,.2,.5,0))],-10,12,PaletteBoundary.Transparent,PaletteBoundary.Hold);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TypographyMatchesReferenceAtDifferentDetailAndPreviewScales(bool preview)
    {
        using var op=new TypesetOperation();
        using var fast=new TypographyFieldCache();
        using var reference=new TypographyFieldCache(usePreparedFill:false);
        var source=new FEisel(420,350);
        source.Fill((_,_)=>new rgba_f(.2f,.3f,.4f,.6f));
        op.Text.Value="B O g Q\nTiny counters";
        op.Size.Value=30;op.Rotation.Value=13;
        var s=op.Settings with {Palette=Contrast,PaletteScale=1.7,Opacity=.7};
        Match(reference.Render(source,s,preview),fast.Render(source,s,preview));
        Assert.Equal(1,fast.FillPreparationBuilds);
        Assert.True(fast.FillStatistics.ReferenceQueries<fast.FieldSamples);
        var coarse=s with {GeometricDetail=4,PaletteScale=.7};
        Match(reference.Render(source,coarse,preview),fast.Render(source,coarse,preview));
        Assert.Equal(1,fast.FillPreparationBuilds);
        Assert.Equal(2,fast.ExpansionBuilds);
        var changed=coarse with {Palette=TypesetOperation.Preset(3)};
        Match(reference.Render(source,changed,preview),fast.Render(source,changed,preview));
        Assert.Equal(1,fast.FillPreparationBuilds);
        fast.Render(source,changed,preview);
        Assert.True(fast.Diagnostics!.CacheHit);
        Assert.Equal(0,fast.FillPreparationMilliseconds);
        Assert.Equal(0,fast.FillMilliseconds);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MixedRuleSvgMatchesReferenceWithOpenPathsAndHeldExterior(bool preview)
    {
        using var op=new TypesetOperation();
        using var fast=new TypographyFieldCache();
        using var reference=new TypographyFieldCache(usePreparedFill:false);
        var src=new FEisel(370,340);
        var svg=new SvgSettings("""
            <svg viewBox="0 0 100 100">
              <path fill-rule="evenodd" d="M5 5 H40 V40 H5 Z M12 12 H33 V33 H12 Z"/>
              <circle cx="30" cy="30" r="10"/>
              <ellipse cx="75" cy="75" rx="12" ry="15"/>
              <path d="M10 80 Q35 40 55 80" />
              <path fill="none" d="M1 50 L99 50"/>
            </svg>
            """,.8,PathInterpretation.Silhouette,17,TextAnchor.Center);
        var settings=op.Settings with{Svg=svg,Palette=Contrast,PaletteScale=.35};
        Match(reference.Render(src,settings,preview),fast.Render(src,settings,preview));
        var held=settings with{Palette=Contrast.WithStops([
            new(-10,new(.1,.4,.5,.2)),..Contrast.Stops.Skip(1)]).WithBoundaries(PaletteBoundary.Hold,PaletteBoundary.Hold),PaletteScale=2};
        Match(reference.Render(src,held,preview),fast.Render(src,held,preview));
        Assert.Equal(1,fast.FillPreparationBuilds);
        var center=held with{Svg=svg with{Interpretation=PathInterpretation.Centerline}};
        Match(reference.Render(src,center,preview),fast.Render(src,center,preview));
        Assert.Equal(0,fast.FillPreparationMilliseconds);
        Assert.Equal(0,fast.FillMilliseconds);
        Assert.Equal(0,fast.FillStatistics.ReferenceQueries);
        Match(reference.Render(src,settings,preview),fast.Render(src,settings,preview));
        Assert.Equal(1,fast.FillPreparationBuilds);
        // A cold centerline must acquire no prepared fill at all.
        using var cold=new TypographyFieldCache();
        cold.Render(src,center,preview);
        Assert.Equal(0,cold.FillPreparationBuilds);
        Assert.Equal(0,cold.PreparedFillBytes);
    }

    [Fact]
    public void DisconnectedClosedRegionsMatchReference()
    {
        using var op=new TypesetOperation();
        using var fast=new TypographyFieldCache();
        using var reference=new TypographyFieldCache(usePreparedFill:false);
        var src=new FEisel(300,240);
        var settings=op.Settings with{Svg=new(SvgSpecimens.All[9].Markup,.95,PathInterpretation.Silhouette,0,TextAnchor.Center),
            Palette=Contrast,PaletteScale=.1};
        Match(reference.Render(src,settings,false),fast.Render(src,settings,false));
        Assert.True(fast.RegionCount>1);
        Assert.Equal(1,fast.FillPreparationBuilds);
    }

    private static void Match(FEisel a,FEisel b)
    {
        Assert.Equal(a.Width,b.Width);Assert.Equal(a.Height,b.Height);
        for(int j=0;j<a.Height;j++)for(int i=0;i<a.Width;i++)
            Assert.Equal(a.m[j,i],b.m[j,i]);
    }
}
