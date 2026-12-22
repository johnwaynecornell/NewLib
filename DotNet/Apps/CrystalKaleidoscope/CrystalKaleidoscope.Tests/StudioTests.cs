using System.Drawing;
using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using SkiaSharp;
using Xunit;

namespace CrystalKaleidoscope.Tests;

public sealed class StudioTests
{
    private static void Near(Pnt a,Pnt b,double tolerance=1e-8)
    {Assert.InRange(Math.Abs(a.X-b.X),0,tolerance);Assert.InRange(Math.Abs(a.Y-b.Y),0,tolerance);}

    [Theory]
    [InlineData(1)] [InlineData(3)] [InlineData(6)] [InlineData(16)]
    public void PeriodicReflectionAndRadialDistance(int pairs)
    {
        var s=new OpticalSettings(pairs,1.7f,-.1f,.2f);
        double aperture=s.ApertureTurns*Math.Tau,sector=s.SectorAngle;
        Pnt At(double angle)=>new(.7*Math.Cos(angle),.7*Math.Sin(angle));
        for(int i=-5;i<8;i++)
        {
            double spoke=aperture+i*sector;
            Near(Optics.Fold(At(spoke-.17*sector),s),Optics.Fold(At(spoke+.17*sector),s));
            Near(Optics.Fold(At(spoke+.01),s),Optics.Fold(At(spoke+.01+Math.Tau),s));
            Near(Optics.Fold(At(spoke-1e-9),s),Optics.Fold(At(spoke+1e-9),s));
            Assert.InRange(Math.Abs(Optics.Fold(At(spoke+.01),s).d-.7/s.Magnification),0,1e-8);
        }
        Near(default,Optics.Fold(default,s));
        Near(new(.9,.2),Optics.Wrap(new(-.1,4.2)));
        Near(new(.5,0),Optics.Fold(new(1,0),new OpticalSettings(4,2,0,0)));
        Near(new(0,.5),Optics.Fold(new(1,0),new OpticalSettings(4,2,0,.25f)));
    }

    [Theory]
    [InlineData(1)] [InlineData(6)] [InlineData(16)]
    public void RasterSectorsMatchFoldAndWrappedBilinearSampling(int pairs)
    {
        const int w=127,h=95,n=8;
        using var tile=new SKBitmap(n,n,SKColorType.Rgba8888,SKAlphaType.Opaque);
        var feisel=new FEisel(n,n);
        feisel.Fill((x,y)=>
        {
            var c=new SKColor((byte)(x*30+5),(byte)(y*29+4),(byte)((x+y)*13+3));
            tile.SetPixel(x,y,c);
            return new rgba_f(c.Red/255f,c.Green/255f,c.Blue/255f,1);
        });
        using var bitmap=new SKBitmap(w,h);
        using var canvas=new SKCanvas(bitmap);
        canvas.Clear(SKColors.Magenta);
        using var renderer=new KaleidoscopeRenderer();
        var settings=new OpticalSettings(pairs,.52f,-.27f,.37f);
        var origin=new Pnt(-.22,2.81);
        renderer.Draw(canvas,new(0,0,w,h),tile,settings,origin,.11,new(),new(1,1,1,1));
        canvas.Flush();
        for(int y=0;y<h;y++)
        for(int x=0;x<w;x++)
        {
            var p=Optics.Sample(new((x+.5-w/2.0)/h,(y+.5-h/2.0)/h),origin,settings,.11);
            var expected=SpatialSampling.Sample(feisel,p.X*n-.5,p.Y*n-.5);
            var actual=bitmap.GetPixel(x,y);
            Assert.InRange(Math.Abs(actual.Red-expected.r*255),0,3.5);
            Assert.InRange(Math.Abs(actual.Green-expected.g*255),0,3.5);
            Assert.InRange(Math.Abs(actual.Blue-expected.b*255),0,3.5);
            Assert.Equal((byte)255,actual.Alpha);
        }
    }

    [Fact]
    public void SeededRenewalIndependentOfFramePartitionAndBounded()
    {
        var settings=new ShapeSettings(Population:12);
        var life=new LifecycleSettings(.5f,1,.5f);
        var a=new SourceScene(); var b=new SourceScene();
        a.Regenerate(71,settings,life);b.Regenerate(71,settings,life);
        Assert.Equal(a.Shapes,b.Shapes);
        a.Advance(12.375,settings,life);
        for(int i=0;i<99;i++)b.Advance(.125,settings,life);
        Assert.Equal(a.Shapes,b.Shapes);
        Assert.All(a.Shapes,s=>{Assert.True(s.Born<=a.Time);Assert.True(s.End>a.Time);Assert.InRange(s.Opacity(a.Time),0,1);});
        a.Advance(0,settings with{Population=8},life);
        Assert.Equal(8,a.Shapes.Count);
        var specimen=new ShapeInstance(.5,.5,1,0,ShapeKind.Rings,Treatment.Outline,0,0,life);
        Assert.Equal(0,specimen.Opacity(0));Assert.Equal(.5f,specimen.Opacity(.25));
        Assert.Equal(1,specimen.Opacity(1));Assert.Equal(.5f,specimen.Opacity(1.75));Assert.Equal(0,specimen.Opacity(2));
        var copies=SourceRenderer.Copies(.02,.98,.1).ToArray();
        Assert.Equal(4,copies.Length);
        Assert.Contains(copies,p=>p.X>1&&p.Y<0);
    }

    [Fact]
    public void GlideAndReflectedDragAreContinuousEvenWhilePaused()
    {
        var motion=new Motion(50); var another=new Motion(50);
        var config=new MotionSettings(Duration:2,Radius:.8f);
        motion.Advance(7.25,config);
        for(int i=0;i<29;i++)another.Advance(.25,config);
        Near(motion.Origin,another.Origin);
        Assert.Equal(motion.Rotation,another.Rotation,8);
        using var studio=new Studio();
        studio.Playing=false;
        var view=new ArtworkView(studio){Bounds=new(0,0,500,500)};
        var optical=studio.Settings.Optics.Value;
        var initial=studio.Motion.Origin;
        PointF start=new(350,245),cross=new(350,255);
        Pnt Fold(PointF p)=>Optics.Fold(new((p.X-250)/500.0,(p.Y-250)/500.0),optical);
        view.PointerDown(start,CrystalMouseButton.Left);
        view.PointerMove(cross);
        Near(initial+Fold(start),studio.Motion.Origin+Fold(cross));
        Assert.True(studio.Motion.Dragging);
        var before=studio.Motion.Origin;
        studio.Advance(5);Near(before,studio.Motion.Origin);
        studio.Settings.Optics.Value=optical with {Magnification=2};
        view.OpticsChanged();view.PointerMove(cross);Near(before,studio.Motion.Origin);
        view.CancelPointerCapture();Assert.False(studio.Motion.Dragging);
        studio.Playing=true;studio.Advance(.001);
        Assert.InRange((studio.Motion.Origin-before).d,0,.001);
    }

    [Fact]
    public void ImmutableCompositeEditorAndWholeValueValidation()
    {
        var settings=new StudioSettings();
        using var editor=new CompoundEditor<OpticalSettings>(settings.Optics,new AnsiSkiaRenderer(),e=>
            e.Slider("Pairs",1,16,s=>s.MirrorPairs,(s,v)=>s with{MirrorPairs=(int)v}));
        int notifications=0;settings.Optics.ValueChanged+=_=>notifications++;
        Assert.True(editor.TryCommit(settings.Optics.Value with{MirrorPairs=10}));
        Assert.Equal(20,settings.Optics.Value.Sectors);Assert.Equal(1,notifications);
        Assert.False(editor.TryCommit(settings.Optics.Value with{Magnification=0}));
        Assert.Equal(1,notifications);Assert.NotNull(editor.ValidationError);
        editor.RevertDraft();Assert.Null(editor.ValidationError);
    }

    [Fact]
    public void RenderAndCaptureAreNonDestructiveAndProtected()
    {
        using var studio=new Studio();
        using var bitmap=new SKBitmap(320,240);
        using var canvas=new SKCanvas(bitmap);
        var area=new SKRect(0,0,320,240);
        studio.Draw(canvas,area);
        var original=bitmap.Pixels;
        studio.Settings.Color.Value=new(true,0,1);
        studio.Draw(canvas,area);Assert.Equal(original,bitmap.Pixels);
        var source=studio.Source.Tile.Pixels;
        studio.Settings.Color.Value=new(true,.4f,.5f);
        studio.Draw(canvas,area);
        Assert.NotEqual(original,bitmap.Pixels);
        Assert.Equal(source,studio.Source.Tile.Pixels);
        Assert.True(original.Distinct().Count()>100);
        string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".png");
        try
        {
            studio.Capture(path,320,240);
            var bytes=File.ReadAllBytes(path);
            using var image=SKBitmap.Decode(bytes);
            Assert.Equal(320,image.Width);Assert.Equal(240,image.Height);
            Assert.Throws<IOException>(()=>studio.Capture(path,320,240));
            Assert.Equal(bytes,File.ReadAllBytes(path));
        }
        finally{File.Delete(path);}
    }

    [Fact]
    public void StudioPanelRendersAtVariedSizesAndWithdrawsCapture()
    {
        using var panel=new StudioPanel(new CrystalPanelServices());
        panel.Studio.Playing=false;
        foreach(var (w,h) in new[]{(1260,840),(640,700),(160,100),(1260,840)})
        {
            var plan=panel.Host.Layout.Suggest((w,h)).Single();
            panel.Host.Layout.Arrange(plan,(0,0));
            using var bmp=new SKBitmap(w,h);
            using var canvas=new SKCanvas(bmp);
            panel.Host.OnDraw(canvas);
        }
        panel.Host.SetFocus(true);
        panel.Host.PointerDown(new(panel.Artwork.Bounds.X+50,panel.Artwork.Bounds.Y+50),CrystalMouseButton.Left);
        Assert.True(panel.Studio.Motion.Dragging);
        panel.TogglePresentation();
        var full=panel.Host.Layout.Suggest((800,600)).Single();
        panel.Host.Layout.Arrange(full,(0,0));
        Assert.False(panel.Studio.Motion.Dragging);
        Assert.Equal(800,panel.Artwork.Bounds.Width);
        panel.Dispose();
        panel.Studio.Settings.Optics.Value=new();
    }
}
