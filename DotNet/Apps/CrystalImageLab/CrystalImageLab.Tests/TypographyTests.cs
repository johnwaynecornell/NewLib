using CrystalImageLab.Operations;
using CrystalCatalystLibrary.net;
using System.Drawing;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using NewLib_Crystal;
using SkiaSharp;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class TypographyTests
{
    private static PaletteDefinition Palette() => new([
        new(-12,new(2,-.5,0,0)),new(null,new(1,0,0,.4)),
        new(null,new(0,1,0,.5)),new(0,new(0,0,1,1)),
        new(null,new(1,1,1,.5)),new(8,new(2,2,2,.8))],-12,8,PaletteBoundary.Transparent);

    [Fact]
    public void ResolvesArbitraryDomainAndPreservesOrderAndHistoricalInterpolation()
    {
        var p=Palette();
        Assert.Equal(new double[]{-12,-8,-4,0,4,8},p.Resolved.Stops.Select(s=>s.Position));
        Assert.Equal(default,p.Resolved.Evaluate(-13));
        Assert.Equal(p.Stops[^1].Color,p.Resolved.Evaluate(double.PositiveInfinity));
        Assert.Equal(p.Stops[0].Color.Interpolate(p.Stops[1].Color,.5),p.Resolved.Evaluate(-10));
        var stops=p.Stops.ToArray();
        var copied=p.WithStops(stops);
        stops[0]=default;
        Assert.Equal(p.Stops[0],copied.Stops[0]);
        Assert.Throws<ArgumentException>(()=>p.WithStops(p.Stops.Reverse()));
        Assert.Throws<ArgumentException>(()=>p.WithStops([new(0,default),new(0,default)]));
        Assert.Throws<ArgumentException>(()=>p.WithStops([new(double.NaN,default)]));
        Assert.Throws<ArgumentException>(()=>p.WithStops([]));
        var distributed=p.WithStops([new(null,default),new(null,default),new(null,default)]);
        Assert.Equal(new double[]{-12,-2,8},distributed.Resolved.Stops.Select(s=>s.Position));
        Assert.Equal(-2,p.WithStops([new(null,default)]).Resolved.Minimum);
    }

    [Fact]
    public void EditorUsesWholeDefinitionAndRetainsDoublePrecision()
    {
        var p=new Parameter<PaletteDefinition>("palette",new("Palette","",Palette()));
        int changes=0;p.ValueChanged+=_=>changes++;
        var renderer=new AnsiSkiaRenderer();
        using var editor=new CrystalPaletteEditor(p,new CrystalParameterEditorOptions(renderer));
        editor.Select(1);
        editor.ToggleAnchor();
        Assert.Equal(-8,p.Value.Stops[1].Position); Assert.Equal(1,changes);
        editor.EditText(0,"-");
        Assert.NotNull(editor.ValidationError);Assert.Equal(1,changes);
        editor.RevertDraft();
        editor.EditText(3,"1.12345678901234");
        Assert.Equal(1.12345678901234,p.Value.Stops[1].Color.r);
        Assert.Equal(.4,p.Value.Stops[1].Color.a);
        Assert.Equal(2,changes);
        p.Value=Palette();
        Assert.Equal(1,editor.SelectedIndex);
        editor.Insert();Assert.Equal(7,p.Value.Stops.Count);
        editor.Remove();Assert.Equal(6,p.Value.Stops.Count);
        foreach(var (w,h) in new[]{(260,200),(800,240),(100,100)})
        {
            var plan=Assert.Single(editor.Host.Layout.Suggest((w,h)));
            editor.Host.Layout.Arrange(plan,(0,0));
            using var bitmap=new SKBitmap(w,h);using var canvas=new SKCanvas(bitmap);
            editor.Host.OnDraw(canvas);
        }
    }

    [Fact]
    public void AnchoredMarkersDragThroughHostWithoutLosingCaptureOrReordering()
    {
        var p = new Parameter<PaletteDefinition>("palette", new("Palette", "", Palette()));
        using var editor = new CrystalPaletteEditor(p, new CrystalParameterEditorOptions(new AnsiSkiaRenderer()));
        var host = editor.Host;
        var plan = Assert.Single(host.Layout.Suggest((402, 260)));
        host.Layout.Arrange(plan, (0, 0));
        host.SetFocus(true);

        // The anchor at zero sits at 60% across the [-12,8] domain.
        float x = 5 + 390 * .6f;
        host.PointerDown(new PointF(x, 22), CrystalMouseButton.Left);
        Assert.Equal(3, editor.SelectedIndex);
        host.PointerMove(new PointF(x + 19.5f, 22));
        Assert.Equal(1, p.Value.Stops[3].Position!.Value, 5);
        Assert.Same(plan, host.Accepted);
        host.PointerMove(new PointF(x + 39, 22));
        Assert.Equal(2, p.Value.Stops[3].Position!.Value, 5);
        Assert.Null(p.Value.Stops[4].Position); // distributed neighbors follow
        var beforeCrossing = p.Value;
        host.PointerMove(new PointF(401, 22)); // would coincide with final anchor
        Assert.Same(beforeCrossing, p.Value);
        host.PointerUp(new PointF(401, 22), CrystalMouseButton.Left);
        Assert.Same(beforeCrossing, p.Value);

        // A hollow marker only selects; it never turns into an anchor by dragging.
        float distributed = 5 + 390 * (float)((p.Value.Resolved.Stops[4].Position + 12) / 20);
        host.PointerDown(new PointF(distributed, 22), CrystalMouseButton.Left);
        Assert.Equal(4, editor.SelectedIndex);
        host.PointerMove(new PointF(distributed - 30, 22));
        host.PointerUp(new PointF(distributed - 30, 22), CrystalMouseButton.Left);
        Assert.Same(beforeCrossing, p.Value);

        // The externally supplied replacement wins over an in-flight drag.
        x = 5 + 390 * .7f;
        host.PointerDown(new PointF(x, 22), CrystalMouseButton.Left);
        var replacement = Palette();
        p.Value = replacement;
        host.PointerMove(new PointF(x - 40, 22));
        host.PointerUp(new PointF(x - 40, 22), CrystalMouseButton.Left);
        Assert.Same(replacement, p.Value);
    }

    [Fact]
    public void PaletteColorSlidersAreProjectionsAndInlineSectionCanCollapse()
    {
        var p = new Parameter<PaletteDefinition>("palette", new("Palette", "", Palette()));
        using var editor = new CrystalPaletteEditor(p, new CrystalParameterEditorOptions(new AnsiSkiaRenderer()));
        editor.Select(1);
        editor.EditText(4, "0.1234567890123456");
        int changes = 0;
        p.ValueChanged += _ => changes++;
        Assert.Equal(10, editor.PreferredRows);
        var plan = Assert.Single(editor.Host.Layout.Suggest((402, 260)));
        editor.Host.Layout.Arrange(plan, (0, 0));
        editor.Host.SetFocus(true);
        // R slider occupies x=229..400, row 6. Its float gesture changes R only.
        editor.Host.PointerDown(new PointF(315, 169), CrystalMouseButton.Left);
        editor.Host.PointerMove(new PointF(350, 169));
        editor.Host.PointerUp(new PointF(350, 169), CrystalMouseButton.Left);
        Assert.InRange(p.Value.Stops[1].Color.r, .65, .85);
        Assert.Equal(.1234567890123456, p.Value.Stops[1].Color.g);
        Assert.Equal(.4, p.Value.Stops[1].Color.a);
        Assert.True(changes >= 2);
        var committed = p.Value;
        editor.EditText(3, "-");
        Assert.NotNull(editor.ValidationError);
        editor.ColorExpanded = false;
        Assert.Null(editor.ValidationError);
        Assert.Equal(6, editor.PreferredRows);
        editor.ColorExpanded = true;
        Assert.Equal(10, editor.PreferredRows);
        Assert.Same(committed, p.Value);
        editor.Select(0); // alpha zero, but red is extended
        var expandedPlan = Assert.Single(editor.Host.Layout.Suggest((402, 260)));
        editor.Host.Layout.Arrange(expandedPlan, (0, 0));
        using var image = new SKBitmap(402, 260);
        using var canvas = new SKCanvas(image);
        editor.Host.OnDraw(canvas);
        Assert.Equal(SKColors.Red, image.GetPixel(15, 143));
        Assert.NotEqual(SKColors.Red, image.GetPixel(70, 143));
    }

    [Fact]
    public void PaletteRgbLockEditsWholeColorAndNeverChangesSelectedStopsImplicitly()
    {
        var p = new Parameter<PaletteDefinition>("palette", new("Palette", "", Palette()));
        using var editor = new CrystalPaletteEditor(p, new CrystalParameterEditorOptions(new AnsiSkiaRenderer()));
        var host = editor.Host;
        var plan = Assert.Single(host.Layout.Suggest((402, 260)));
        host.Layout.Arrange(plan, (0, 0));
        host.SetFocus(true);
        var lockSlot = Assert.Single(plan.Children.Single().Proposition.Children, s => s.Offset.X > 330 && s.Offset.Y == 130);
        Assert.InRange(lockSlot.Proposition.Size.Width, 16, 68);
        Assert.InRange(lockSlot.Proposition.Size.Height, 16, 26);
        PointF center = new(lockSlot.Offset.X + lockSlot.Proposition.Size.Width / 2,
            lockSlot.Offset.Y + lockSlot.Proposition.Size.Height / 2);
        int changes = 0;
        p.ValueChanged += _ => changes++;
        var original = p.Value;
        Assert.False(editor.RgbLinked);
        host.PointerDown(center, CrystalMouseButton.Left);
        host.PointerUp(center, CrystalMouseButton.Left);
        Assert.True(editor.RgbLinked);
        Assert.Equal(new rgba_d(2, 2, 2, 0), p.Value.Stops[0].Color);
        Assert.Equal(1, changes);
        Assert.Same(plan, host.Accepted);
        Assert.Equal(original.Stops.Skip(1), p.Value.Stops.Skip(1));

        editor.EditText(4, "-0.1234567890123456");
        Assert.Equal(new rgba_d(-.1234567890123456, -.1234567890123456, -.1234567890123456, 0),
            p.Value.Stops[0].Color);
        Assert.Equal(2, changes);
        // A slider gesture also updates all three channels in one proposal.
        host.PointerDown(new PointF(315, 169), CrystalMouseButton.Left);
        host.PointerUp(new PointF(315, 169), CrystalMouseButton.Left);
        var color = p.Value.Stops[0].Color;
        Assert.InRange(color.r, .4, .6);
        Assert.Equal(color.r, color.g);
        Assert.Equal(color.r, color.b);
        Assert.Equal(3, changes);
        editor.EditText(6, "0.1234567890123456");
        Assert.Equal(new rgba_d(color.r, color.g, color.b, .1234567890123456), p.Value.Stops[0].Color);
        Assert.Equal(4, changes);
        editor.EditText(5, "-");
        Assert.NotNull(editor.ValidationError);
        Assert.Equal(4, changes);
        editor.RevertDraft();

        var committed = p.Value;
        editor.Select(4); // already grey: keep the presentation link
        Assert.True(editor.RgbLinked);
        editor.Select(1); // saturated red: withdraw without changing the palette
        Assert.False(editor.RgbLinked);
        Assert.Same(committed, p.Value);
        Assert.Equal(4, changes);

        editor.ToggleRgbLink();
        Assert.True(editor.RgbLinked);
        editor.ChangeColor(new rgba_d(.2, .4, .6, .8)); // complete named-color-style assignment
        Assert.False(editor.RgbLinked);
        Assert.Equal(new rgba_d(.2, .4, .6, .8), p.Value.Stops[1].Color);
        editor.Select(4);
        editor.ToggleRgbLink();
        Assert.True(editor.RgbLinked);
        p.Value = original.WithStops(original.Stops.Select((stop, i) =>
            i == 4 ? stop with { Color = new rgba_d(.1, .2, .3, .4) } : stop));
        Assert.False(editor.RgbLinked);
        Assert.Equal(new rgba_d(.1, .2, .3, .4), p.Value.Stops[4].Color);

        editor.Select(5);
        committed = p.Value;
        editor.ToggleRgbLink();
        Assert.True(editor.RgbLinked);
        editor.ToggleRgbLink();
        Assert.False(editor.RgbLinked);
        Assert.Same(committed, p.Value);
    }

    [Fact]
    public void PaletteRgbLockRespectsValidationAndReadOnlyParameters()
    {
        var value = Palette();
        var p = new Parameter<PaletteDefinition>("palette", new("Palette", "", value,
            validate: v => v.Stops[0].Color.g > 1 ? "Too much green" : null));
        using var editor = new CrystalPaletteEditor(p, new CrystalParameterEditorOptions(new AnsiSkiaRenderer()));
        editor.ToggleRgbLink();
        Assert.False(editor.RgbLinked);
        Assert.Same(value, p.Value);
        Assert.Equal("Too much green", editor.ValidationError);
        editor.RevertDraft();
        editor.Select(4);
        editor.ToggleRgbLink();
        Assert.True(editor.RgbLinked);
        editor.Enabled = false;
        editor.ToggleRgbLink();
        Assert.True(editor.RgbLinked);
        Assert.Same(value, p.Value);

        var readOnly = new Parameter<PaletteDefinition>("readonly", p.Meta, getter: () => value);
        using var readOnlyEditor = new CrystalPaletteEditor(readOnly, new CrystalParameterEditorOptions(new AnsiSkiaRenderer()));
        readOnlyEditor.ToggleRgbLink();
        Assert.False(readOnlyEditor.RgbLinked);
        Assert.Same(value, readOnly.Value);
    }

    [Fact]
    public void DirectedDistanceGridMatchesExistingComputation()
    {
        var p=new PathAdapter();p.MoveTo(new Pnt2D_d(0,0));p.LineTo(new Pnt2D_d(4,0));
        for(int i=0;i<100;i++)
        {p.MoveTo(new Pnt2D_d(12+i,10+i%7));p.LineTo(new Pnt2D_d(13+i,11+i%7));}
        var grid=p.ComputeDistances(5,4);
        var legacy=p.Compute(5,4);
        for(int y=0;y<4;y++)for(int x=0;x<5;x++)Assert.Equal(legacy[y,x].mv,grid[y,x]);
        Assert.Equal(grid[2,3],p.ComputeDistances(1,1,3,2)[0,0]);
    }

    [Fact]
    public void GeometryAndFieldSurvivePaletteAndPlacementChanges()
    {
        using var op=new TypesetOperation();using var cache=new TypographyFieldCache();
        op.Text.Value="O";op.Size.Value=50;op.Fit.Value=false;
        var source=new FEisel(100,80);source.Fill(new rgba_f(.1f,.2f,.3f,.5f));
        var settings=op.Settings;
        var first=cache.Render(source,settings,false);
        Assert.Equal(1,cache.GeometryBuilds);Assert.Equal(1,cache.FieldBuilds);
        Assert.Contains(first.m.Cast<rgba_f>(),p=>p.a>.5f);
        Assert.All(source.m.Cast<rgba_f>(),p=>Assert.Equal(.5f,p.a));
        var second=cache.Render(source,settings with {X=.6,Palette=TypesetOperation.Preset(2)},false);
        Assert.Equal(1,cache.GeometryBuilds);Assert.Equal(1,cache.FieldBuilds);
        Assert.NotEqual(first.m.Cast<rgba_f>().ToArray(),second.m.Cast<rgba_f>().ToArray());
        cache.Render(source,settings with {Palette=TypesetOperation.Preset(1)},false);
        Assert.Equal(1,cache.GeometryBuilds);Assert.Equal(2,cache.FieldBuilds);
        var empty=cache.Render(source,settings with {Typography=settings.Typography with {Text="  \n"}},false);
        Assert.Equal(source.m.Cast<rgba_f>(),empty.m.Cast<rgba_f>());
        Assert.NotSame(source.m,empty.m);
    }

    [Fact]
    public void OutlineLayoutUsesAdvancesAndWindingHoles()
    {
        using var op=new TypesetOperation();
        var t=op.Settings.Typography with {Text="O",Size=80,Fit=false,Anchor=TextAnchor.TopLeft};
        using var o=TypographyFieldCache.Acquire(t,400,200,1);
        Assert.False(o.IsEmpty);
        Assert.False(o.Contains(o.Bounds.MidX,o.Bounds.MidY));
        using var shifted=TypographyFieldCache.Acquire(t with {Text=" O"},400,200,1);
        Assert.True(shifted.Bounds.Left>o.Bounds.Left);
        using var multiline=TypographyFieldCache.Acquire(t with {Text="O\nO"},400,200,1);
        Assert.True(multiline.Bounds.Height>o.Bounds.Height);
    }

    [Fact]
    public void StraightAlphaCompositionRetainsExtendedColor()
    {
        var result=TypographyFieldCache.Composite(new rgba_f(0,2,0,.5f),new rgba_d(3,0,-2,.5),1);
        Assert.Equal(new rgba_f(2,2f/3,-4f/3,.75f),result);
        Assert.Equal(new rgba_f(2,3,4,0),TypographyFieldCache.Composite(new(2,3,4,0),new(8,8,8,0),1));
    }

    [Fact]
    public void PreviewCoalescesAndFinalDocumentHasNoDuplicateOverlay()
    {
        string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".png");
        WorkingImage.SavePng(new FEisel(120,80),path);
        try
        {
            using var panel=new ImagePanel(new CrystalPanelServices(),path);
            var t=panel.Inspector.Operations.OfType<TypesetOperation>().Single();
            panel.Inspector.Select(t);t.Text.Value="A";
            Wait(()=>panel.IsProcessing);
            t.GeometricDetail.Value=2;
            t.Text.Value=""; // any old nonempty result is obsolete
            Wait(()=>panel.PreviewReady&&!panel.IsProcessing);
            Assert.All(panel.SelectedDocument!.Viewport.TypesetPreview!.m.Cast<rgba_f>(),p=>Assert.Equal(0,p.a));
            Assert.True(panel.Inspector.TypesetDiagnostics!.Preview);
            Assert.Equal(2,panel.Inspector.TypesetDiagnostics.Detail);
            Assert.Equal(0,panel.Inspector.TypesetDiagnostics.Primitives);
            t.Text.Value="O";
            Wait(()=>panel.PreviewReady&&!panel.IsProcessing &&
                panel.SelectedDocument!.Viewport.TypesetPreview!.m.Cast<rgba_f>().Any(p=>p.a>0));
            Assert.True(panel.Inspector.TypesetDiagnostics!.Preview);
            Assert.True(panel.Inspector.TypesetDiagnostics.Primitives>0);
            var original=panel.SelectedDocument!;
            Assert.True(panel.ApplySelectedOperation());
            Wait(()=>panel.Documents.Count==2&&!panel.IsProcessing);
            Assert.NotSame(original,panel.SelectedDocument);
            Assert.Null(panel.SelectedDocument!.Viewport.TypesetPreview);
            Assert.False(panel.Inspector.TypesetDiagnostics!.Preview);
            Assert.Equal(2,panel.Inspector.TypesetDiagnostics.Detail);
            Assert.False(panel.OnCloseRequested()); panel.KeepOpen();
            void Wait(Func<bool> condition)
            {
                Assert.True(SpinWait.SpinUntil(()=>{panel.AfterIdle();Thread.Sleep(10);return condition();},TimeSpan.FromSeconds(60)));
            }
        }
        finally{File.Delete(path);}
    }

    [Fact]
    public void TypesetPagesDrawAtSeveralSizes()
    {
        using var panel=new ImagePanel(new CrystalPanelServices(),null);
        panel.Inspector.Select(panel.Inspector.Operations.OfType<TypesetOperation>().Single());
        foreach(var page in Enum.GetValues<PathArtPage>())
        {
            panel.Inspector.SelectTypesetPage(page);
            if (page == PathArtPage.Treatment)
            {
                float expanded = panel.Inspector.PreferredHeight(400);
                panel.Inspector.TreatmentEditor.ColorExpanded = false;
                Assert.True(panel.Inspector.PreferredHeight(400) < expanded);
                var collapsedPlan = Assert.Single(panel.Host.Layout.Suggest((1000, 720)));
                panel.Host.Layout.Arrange(collapsedPlan, (0, 0));
                panel.Inspector.TreatmentEditor.ColorExpanded = true;
                Assert.Equal(expanded, panel.Inspector.PreferredHeight(400));
            }
            foreach(var (w,h) in new[]{(1000,720),(320,600),(1600,1000)})
            {
                var plan=Assert.Single(panel.Host.Layout.Suggest((w,h)));
                panel.Host.Layout.Arrange(plan,(0,0));
                using var bitmap=new SKBitmap(w,h);using var canvas=new SKCanvas(bitmap);
                panel.Host.OnDraw(canvas);
            }
        }
    }
}
