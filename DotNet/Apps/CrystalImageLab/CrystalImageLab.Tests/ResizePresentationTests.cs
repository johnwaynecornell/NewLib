using NewLib_Crystal;
using JWCEssentials.net.Binding;
using CrystalImageLab.Operations;
using CrystalSkia.net;
using CrystalCatalystLibrary.net;
using NewLib;
using SkiaSharp;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class ResizePresentationTests
{
    [Fact]
    public void ProportionalPairUsesOriginalAspectAndSourceRelativeShortcuts()
    {
        var op = new ResizeOperation();
        using var link = new AspectParameterPair(op);
        link.SetSource(640, 480);
        Assert.Equal((640, 480), (op.Width.Value, op.Height.Value));
        link.Edit(true, 101);
        Assert.Equal((101, 76), (op.Width.Value, op.Height.Value));
        link.Edit(false, 300);
        Assert.Equal((400, 300), (op.Width.Value, op.Height.Value));
        for (int i = 0; i < 10; i++) { link.Edit(true, 101); link.Edit(false, 300); }
        Assert.Equal((400, 300), (op.Width.Value, op.Height.Value));
        link.SetLinked(false); link.Edit(false, 123);
        Assert.Equal((400, 123), (op.Width.Value, op.Height.Value));
        link.SetLinked(true);
        Assert.Equal((400, 300), (op.Width.Value, op.Height.Value));
        link.Percentage(50); link.Percentage(50);
        Assert.Equal((320, 240), (op.Width.Value, op.Height.Value));
        link.SetSource(100, 200);
        Assert.Equal((320, 640), (op.Width.Value, op.Height.Value));
        op.Height.Value = 100;
        Assert.Equal(50, op.Width.Value);
        Assert.Throws<ArgumentOutOfRangeException>(() => link.Edit(true, 32768));
        Assert.Equal((50, 100), (op.Width.Value, op.Height.Value));
        link.SetLinked(false); link.SetSource(12, 5);
        Assert.Equal((50, 100), (op.Width.Value, op.Height.Value));
        link.ResetSize();
        Assert.Equal((12, 5), (op.Width.Value, op.Height.Value));
        link.SetLinked(true); link.Dispose(); op.Width.Value = 6;
        Assert.Equal(5, op.Height.Value);
    }

    [Fact]
    public void CompositeColorWritesOnceAndLeavesAlphaIndependent()
    {
        var op = new ResizeOperation();
        using var color = new ColorChannels(op.BorderColor);
        int changes = 0;
        op.BorderColor.ValueChanged += _ => changes++;
        color.Set(0, 2);
        Assert.Equal(new rgba_f(2, 0, 0, 0), op.BorderColor.Value);
        Assert.Equal(1, changes);
        color.SetLinked(true);
        Assert.Equal(new rgba_f(2, 2, 2, 0), op.BorderColor.Value);
        Assert.Equal(2, changes);
        color.Set(2, -.4f);
        Assert.Equal(new rgba_f(-.4f, -.4f, -.4f, 0), op.BorderColor.Value);
        Assert.Equal(3, changes);
        color.Set(3, .75f);
        Assert.Equal(new rgba_f(-.4f, -.4f, -.4f, .75f), op.BorderColor.Value);
        Assert.Throws<ArgumentException>(() => color.Set(3, float.NaN));
        op.BorderColor.Value = new(1, 2, 3, 4);
        Assert.False(color.Linked);
        Assert.Equal(4, color.Get(3));
        color.SetLinked(true);
        color.SetColor(HtmlColors.GetColor("RebeccaPurple"));
        Assert.False(color.Linked);
        Assert.Equal((rgba_f)HtmlColors.GetColor("RebeccaPurple"), op.BorderColor.Value);
        color.Dispose();
        op.BorderColor.Value = default;
    }

    [Fact]
    public void PromotedColorEditorHonorsNormalizationAndLifecycle()
    {
        rgba_f storage = new(1, 2, 3, .5f);
        int writes = 0;
        var p = new Parameter<rgba_f>("color", new("Color", "", storage), () => storage, v =>
        {
            writes++;
            storage = new(v.r, v.g, v.b, MathF.Round(v.a * 4) / 4);
        });
        var renderer = new AnsiSkiaRenderer();
        var editor = new ColorParameterEditor(p, renderer,
            () => new CrystalTextEditor(System.Drawing.RectangleF.Empty, renderer));
        ICrystalParameterEditor contract = editor;
        Assert.Same(p, contract.Parameter);
        editor.EditText(3, "0.32");
        Assert.Equal(.25f, storage.a);
        Assert.Equal("0.25", editor.Text(3));
        editor.EditText(0, "-");
        Assert.NotNull(contract.ValidationError);
        contract.RevertDraft();
        Assert.Equal("1", editor.Text(0));
        Assert.Equal(1, writes);
        editor.SliderMode = CrystalSliderMode.Bounded;
        Assert.Equal(3, storage.b);
        Assert.Equal(1,writes);
        editor.SliderMode = CrystalSliderMode.Open;
        contract.Enabled = false;
        editor.SetColor(default);
        Assert.Equal(1,writes);
        contract.Dispose();
        editor.SetColor(default); // A delayed palette callback must not write to a disposed editor.
        p.Value = new(3,2,1,.75f);
        Assert.Equal(2,writes);

        var readOnly = new Parameter<rgba_f>("read-only", new("Read-only", "", storage), () => storage);
        using var ro = new ColorParameterEditor(readOnly, renderer,
            () => new CrystalTextEditor(System.Drawing.RectangleF.Empty, renderer));
        ro.EditText(0,"4");
        ro.SetChannel(1,9);
        Assert.Equal(3,storage.r);
        Assert.Equal(2,storage.g);
    }

    [Fact]
    public void SliderProjectionDoesNotClampAuthoritativeColorUntilGesture()
    {
        var op = new ResizeOperation();
        using var channels = new ColorChannels(op.BorderColor);
        channels.Set(0, 2.5f);
        using var slider = new CrystalSlider(() => channels.Get(0), v => channels.Set(0, v), mode: CrystalSliderMode.Open)
            { Bounds = new System.Drawing.RectangleF(0, 0, 112, 20) };
        Assert.True(slider.Extended);
        Assert.Equal(1, slider.DisplayValue);
        slider.Refresh();
        Assert.Equal(2.5f, channels.Get(0));
        slider.PointerDown(new(56, 10), CrystalMouseButton.Left);
        slider.PointerUp(new(56, 10), CrystalMouseButton.Left);
        Assert.Equal(.5f, channels.Get(0));
        Assert.False(slider.Extended);
        slider.KeyDown(KeyCode.End, false, false);
        Assert.Equal(1, channels.Get(0));
        channels.Set(0, -3);
        Assert.Equal(0, slider.DisplayValue);
        Assert.Equal(-3, channels.Get(0));
    }

    [Fact]
    public void InspectorPreviewColorDraftsAndPopupAreWithdrawn()
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        var inspector = panel.Inspector;
        var op = inspector.Operations.OfType<ResizeOperation>().Single();
        inspector.Select(op);
        var preview = inspector.CurrentResizePreview!;
        inspector.Aspect.SetSource(640, 480);
        inspector.Percentage(25);
        Assert.Equal(160, preview.Geometry.Width);
        Assert.Equal(120, preview.Geometry.Height);
        inspector.ToggleAspect();
        inspector.EditText("height", "100");
        Assert.Equal(100, preview.Geometry.Height);
        op.Placement.Value = ResizePlacement.Fit;
        Assert.Equal(new ResizeGeometry(640, 480, 160, 100, ResizePlacement.Fit), preview.Geometry);
        inspector.ColorEditor.EditText(0, "2.5");
        Assert.Equal(2.5f, op.BorderColor.Value.r);
        inspector.ColorEditor.EditText(1, "NaN");
        Assert.NotNull(inspector.ValidationError);
        Assert.Equal(0, op.BorderColor.Value.g);
        inspector.ColorEditor.EditText(1, "-1");
        Assert.Null(inspector.ValidationError);
        inspector.ColorEditor.ToggleLink();
        Assert.Equal(new rgba_f(2.5f, 2.5f, 2.5f, 0), op.BorderColor.Value);
        inspector.ColorEditor.SetChannel(3, .25f);
        Assert.Equal(.25f, op.BorderColor.Value.a);
        foreach (var (w, h) in new[] { (1100, 800), (320, 600), (600, 120), (80, 40), (1100, 800) })
            Draw(w, h);
        rgba_f? selected = null;
        panel.Palette.Show(c => selected = c);
        Draw(1100, 800);
        Assert.True(panel.Palette.Visible);
        panel.Palette.KeyDown(KeyCode.Down, false, false);
        panel.Palette.KeyDown(KeyCode.Space, false, false);
        Assert.False(panel.Palette.Visible);
        Assert.NotNull(selected);
        // Real root routing: the popup intercepts an outside click over the operation strip.
        panel.Palette.Show(_ => throw new Exception("Unexpected selection"));
        Draw(1100, 800);
        panel.Host.SetFocus(true);
        panel.Host.PointerDown(new(20, 138), CrystalMouseButton.Left);
        panel.Host.PointerUp(new(20, 138), CrystalMouseButton.Left);
        Assert.False(panel.Palette.Visible);
        Assert.Same(op, inspector.Selected);
        panel.Palette.Show(_ => throw new Exception("Unexpected selection"));
        Draw(320, 600);
        panel.Palette.KeyDown(KeyCode.Escape, false, false);
        Assert.False(panel.Palette.Visible);
        inspector.Reset();
        Assert.Equal(default(rgba_f), op.BorderColor.Value);
        Assert.Equal((640, 480), (op.Width.Value, op.Height.Value));
        int revision = preview.Revision;
        panel.Palette.Show(_ => throw new Exception("Unexpected selection"));
        inspector.Select(inspector.Operations[0]);
        Assert.False(panel.Palette.Visible);
        op.Width.Value = 111;
        Assert.Equal(revision, preview.Revision);
        panel.Dispose();
        op.BorderColor.Value = new(1, 2, 3, 4);

        void Draw(int w, int h)
        {
            var plan = Assert.Single(panel.Host.Layout.Suggest((w, h)));
            panel.Host.Layout.Arrange(plan, (0, 0));
            using var bitmap = new SKBitmap(w, h);
            using var canvas = new SKCanvas(bitmap);
            panel.Host.OnDraw(canvas);
        }
    }

    [Fact]
    public void ResizeBackgroundCapturesDimensionsAndColorWithoutAlteringSource()
    {
        string directory = Path.Combine(Path.GetTempPath(), "Resize-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var source = new FEisel(12, 6);
            source.Fill((x, y) => new rgba_f(x / 12f, y / 6f, .4f, .5f));
            string file = Path.Combine(directory, "source.png");
            WorkingImage.SavePng(source, file);
            int posted = 0;
            using var panel = new ImagePanel(new CrystalPanelServices { RequestClose = () => posted++ }, null, 3);
            Assert.True(panel.OpenPath(file));
            var doc = panel.SelectedDocument!;
            var inspector = panel.Inspector;
            var op = inspector.Operations.OfType<ResizeOperation>().Single();
            inspector.Select(op);
            inspector.ToggleAspect();
            inspector.EditText("width", "4");
            inspector.EditText("height", "4");
            op.Placement.Value = ResizePlacement.Fit;
            op.Resampling.Value = ResizeResampling.Area;
            op.BorderColor.Value = new(2, -1, .5f, .7f);
            var expected = op.Capture().Apply(doc.Image);
            var before = doc.Image.m.Cast<rgba_f>().ToArray();
            Assert.True(panel.ApplySelectedOperation());
            inspector.EditText("width", "8");
            op.BorderColor.Value = default;
            Complete();
            Assert.Null(panel.Host.Cursor);
            Assert.NotSame(doc.Image.m, panel.SelectedDocument!.Image.m);
            Assert.Equal(expected.m.Cast<rgba_f>(), panel.SelectedDocument.Image.m.Cast<rgba_f>());
            Assert.Equal(before, doc.Image.m.Cast<rgba_f>());
            Assert.True(panel.ExportSelected(Path.Combine(directory, "output.png")));
            Assert.False(panel.ExportSelected(Path.Combine(directory, "output.png")));
            Assert.True(panel.ApplySelectedOperation());
            Assert.False(panel.OnCloseRequested());
            panel.ConfirmClose(); Complete();
            Assert.Equal(1, posted);
            Assert.True(panel.OnCloseRequested());
            void Complete() => Assert.True(SpinWait.SpinUntil(() => { panel.AfterIdle(); return !panel.IsProcessing; }, TimeSpan.FromSeconds(10)));
        }
        finally { Directory.Delete(directory, true); }
    }
}
