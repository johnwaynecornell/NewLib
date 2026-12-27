using System.Drawing;
using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using CrystalImageLab.Operations;
using NewLib;
using SkiaSharp;
using Xunit;

namespace CrystalImageLab.Tests;

public class GeometricDetailTests
{
    [Fact]
    public void DetailIsSourcePixelToleranceAndInvalidatesOnlyDerivedGeometry()
    {
        using var op=new TypesetOperation();using var cache=new TypographyFieldCache();
        op.Text.Value="O B";op.Size.Value=80;op.Fit.Value=false;
        var source=new FEisel(640,480);
        var initial=op.Settings;
        cache.Render(source,initial,true);
        Assert.Equal(1,cache.GeometryBuilds);Assert.Equal(1,cache.ExpansionBuilds);Assert.Equal(1,cache.FieldBuilds);
        int edges=cache.PrimitiveCount;
        cache.Render(source,initial with{X=.6,Opacity=.5,Palette=TypesetOperation.Preset(2)},true);
        Assert.True(cache.Diagnostics!.CacheHit);
        Assert.Equal(1,cache.ExpansionBuilds);Assert.Equal(1,cache.FieldBuilds);
        var coarse=initial with{GeometricDetail=4};
        cache.Render(source,coarse,true);
        Assert.Equal(1,cache.GeometryBuilds);Assert.Equal(2,cache.ExpansionBuilds);Assert.Equal(2,cache.FieldBuilds);
        Assert.True(cache.PrimitiveCount<edges);Assert.False(cache.Diagnostics!.CacheHit);
        Assert.Equal(4,cache.Diagnostics.Detail);Assert.True(cache.Diagnostics.Preview);
        cache.Render(source,coarse,false);
        Assert.Equal(2,cache.GeometryBuilds);Assert.Equal(3,cache.ExpansionBuilds);Assert.False(cache.Diagnostics!.Preview);
        Assert.Equal(cache.PrimitiveCount,cache.Diagnostics.Primitives);
    }

    [Theory]
    [InlineData(.1)]
    [InlineData(4)]
    [InlineData(24)]
    public void CoarseExpandedBoundsDoNotLoseCoverageOrChangeGlobalFill(double detail)
    {
        using var op=new TypesetOperation();
        using var combined=new TypographyFieldCache(false);using var normalized=new TypographyFieldCache(true);
        var source=new FEisel(260,240);
        var settings=op.Settings with {Typography=op.Settings.Typography with
            {Text="O    B",Size=38,Fit=false},GeometricDetail=detail,
            Palette=new PaletteDefinition([new(-.4,new(1,0,0,.3)),new(0,new(1,1,1,.8)),
                new(.4,new(0,1,0,.6))],-.4,.4,PaletteBoundary.Transparent,PaletteBoundary.Hold)};
        var a=combined.Render(source,settings,false);var b=normalized.Render(source,settings,false);
        for(int y=0;y<source.Height;y++)for(int x=0;x<source.Width;x++)
        {
            Assert.InRange(Math.Abs(a.m[y,x].r-b.m[y,x].r),0,2e-5);
            Assert.InRange(Math.Abs(a.m[y,x].g-b.m[y,x].g),0,2e-5);
            Assert.InRange(Math.Abs(a.m[y,x].a-b.m[y,x].a),0,2e-5);
        }
        // At coarse detail the exact Skia winding still governs sign;
        // the combined reference keeps the full source bounds for coverage.
        Assert.Contains(a.m.Cast<rgba_f>(),p=>p.a>0);
    }

    [Fact]
    public void NumericDraftAndSliderAreProjectionsOfOneParameter()
    {
        using var panel=new ImagePanel(new CrystalPanelServices(),null);
        var op=panel.Inspector.Operations.OfType<TypesetOperation>().Single();
        panel.Inspector.Select(op);
        var slider=panel.Inspector.DetailSlider;
        panel.Inspector.EditText("geometric-detail","8.125");
        Assert.Equal(8.125,op.GeometricDetail.Value);Assert.True(slider.Extended);
        Assert.Equal(4,slider.DisplayValue);
        panel.Inspector.EditText("geometric-detail","0");
        Assert.NotNull(panel.Inspector.ValidationError);Assert.Equal(8.125,op.GeometricDetail.Value);
        panel.Inspector.EditText("geometric-detail","0.125000000001");
        Assert.Equal(.125000000001,op.GeometricDetail.Value);Assert.False(slider.Extended);
        var host=panel.Inspector.Host;
        var plan=Assert.Single(host.Layout.Suggest((450,600)));host.Layout.Arrange(plan,(0,0));
        slider.PointerDown(new PointF(slider.Bounds.Width*.5f,slider.Bounds.Height*.5f),CrystalMouseButton.Left);
        slider.PointerUp(new PointF(slider.Bounds.Width*.5f,slider.Bounds.Height*.5f),CrystalMouseButton.Left);
        Assert.InRange(op.GeometricDetail.Value,1.5,2.5);
        Assert.Null(panel.Inspector.ValidationError);
        panel.Inspector.Reset();Assert.Equal(.8,op.GeometricDetail.Value);
    }
}
