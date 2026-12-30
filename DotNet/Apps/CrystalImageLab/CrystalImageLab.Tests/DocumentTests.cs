using CrystalSkia.net;
using CrystalCatalystLibrary.net;
using System.Drawing;
using NewLib;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class DocumentTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "ImageLabDocs-" + Guid.NewGuid().ToString("N"));
    public DocumentTests() => Directory.CreateDirectory(folder);
    public void Dispose() => Directory.Delete(folder, true);

    private string Image(string name, int w, int h, rgba_f pixel)
    {
        var image = new FEisel(w, h);
        image.m[0, 0] = pixel;
        string path = Path.Combine(folder, name);
        WorkingImage.SavePng(image, path);
        return path;
    }

    [Fact]
    public void DocumentsOwnWorkingImagesAndExportOnlySelected()
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        var one = Image("one.png", 3, 2, new(1, 0, 0, 1));
        var two = Image("two.png", 2, 4, new(0, 1, 0, 1));
        Assert.True(panel.OpenPath(one));
        var a = panel.SelectedDocument!;
        var aImage = a.Image;
        var extended = new rgba_f(1.1234567f, -.5f, .7f, .25f);
        a.Image.m[1, 2] = extended;
        a.Viewport.Zoom = 1.75f;
        Assert.True(panel.OpenPath(two));
        var b = panel.SelectedDocument!;
        Assert.NotSame(a.Image, b.Image);
        Assert.Equal(1, b.Viewport.Zoom);
        Assert.False(panel.OpenPath(Path.Combine(folder, "missing.png")));
        Assert.Same(b, panel.SelectedDocument);
        Assert.Equal(2, panel.Documents.Count);
        var export = Path.Combine(folder, "output.png");
        Assert.True(panel.ExportSelected(export));
        Assert.False(panel.ExportSelected(export));
        Assert.Equal(2, WorkingImage.Open(export).Width);
        panel.SelectDocument(a);
        Assert.Same(aImage, a.Image);
        Assert.Equal(extended, a.Image.m[1, 2]);
        Assert.Equal(1.75f, a.Viewport.Zoom);
        Assert.NotEqual(export, a.ExportPath);
        panel.SelectDocument(b);
        Assert.Equal(export, b.ExportPath);
        var plan = Assert.Single(panel.Host.Layout.Suggest((600, 400)));
        panel.Host.Layout.Arrange(plan, (0, 0));
        using (var bitmap = new SkiaSharp.SKBitmap(600, 400))
        using (var canvas = new SkiaSharp.SKCanvas(bitmap))
            panel.Host.OnDraw(canvas);
        Assert.Equal(0, a.Image.LockCount); Assert.Equal(0, b.Image.LockCount);
        panel.CloseDocument(b);
        Assert.Same(a, panel.SelectedDocument);
        panel.CloseDocument(a);
        Assert.Empty(panel.Documents);
        Assert.Null(panel.SelectedDocument);
        Assert.True(panel.OpenPath(one));
        Assert.NotSame(aImage, panel.SelectedDocument!.Image);
    }

    [Fact]
    public void HeaderContextSelectsAndUsesExistingDiscardPolicy()
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        using var popup = new CrystalContextualPopup();
        Assert.True(panel.OpenPath(Image("source.png", 4, 4, new(.5f, .25f, 0, 1))));
        var original = panel.SelectedDocument!;
        Assert.True(panel.ApplySelectedOperation());
        Complete(panel);
        var generated = panel.SelectedDocument!;
        Assert.True(generated.IsModified);
        var surface = new RectangleF(0, 0, 1000, 720);

        void Header(float x)
        {
            var plan = Assert.Single(panel.Host.Layout.Suggest((surface.Width, surface.Height)));
            panel.Host.Layout.Arrange(plan, (0, 0));
            panel.Host.SetFocus(true);
            var point = new PointF(x, panel.Inspector.Host.Bounds.Bottom + 12);
            var request = Assert.IsType<CrystalContextRequest>(panel.Host.GetContextRequest(point));
            Assert.True(popup.Show(request, surface));
        }

        Header(15);
        Assert.Same(generated, panel.SelectedDocument); // right-click itself does not select
        popup.KeyDown(KeyCode.Enter, false, false);
        Assert.Same(original, panel.SelectedDocument);
        Header(175);
        popup.KeyDown(KeyCode.Down, false, false);
        popup.KeyDown(KeyCode.Enter, false, false);
        Assert.Same(generated, panel.PendingDiscard);
        Assert.Equal(2, panel.Documents.Count);
        panel.CancelDiscard();
        Header(175);
        popup.KeyDown(KeyCode.Down, false, false);
        popup.KeyDown(KeyCode.Enter, false, false);
        panel.ConfirmDiscard();
        Assert.Single(panel.Documents);
        Assert.Same(original, panel.SelectedDocument);
    }

    [Fact]
    public void InspectorGeneratesIndependentDocumentsValidatesAndConfirmsDiscard()
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        Assert.False(panel.ApplySelectedOperation());
        var path = Image("source.png", 3, 2, new(.5f, .25f, 0, .5f));
        Assert.True(panel.OpenPath(path));
        var original = panel.SelectedDocument!;
        original.Image.m[1, 2] = new rgba_f(2, -.5f, .25f, .25f);
        var inspector = panel.Inspector;
        inspector.Select(inspector.Operations.Single(op => op.Id == "smooth"));
        inspector.EditText("radius", "17");
        Assert.NotNull(inspector.ValidationError);
        Assert.False(panel.ApplySelectedOperation());
        Assert.Single(panel.Documents);
        inspector.Reset();
        Assert.Null(inspector.ValidationError);
        inspector.EditText("radius", "0");
        Assert.True(panel.ApplySelectedOperation());
        Assert.False(panel.ApplySelectedOperation());
        Complete(panel);
        var smooth = panel.SelectedDocument!;
        Assert.Null(smooth.SourcePath);
        Assert.True(smooth.IsModified);
        Assert.Contains("Smooth(0)", smooth.Title);
        Assert.NotSame(original.Image.m, smooth.Image.m);
        Assert.Equal(original.Image.m[1, 2], smooth.Image.m[1, 2]);
        inspector.Select(inspector.Operations.Single(op => op.Id == "sobel"));
        inspector.ChooseNext("direction");
        Assert.True(panel.ApplySelectedOperation());
        Complete(panel);
        var sobel = panel.SelectedDocument!;
        Assert.Contains("Horizontal", sobel.Title);
        Assert.All(sobel.Image.m.Cast<rgba_f>(), p => Assert.Equal(1f, p.a));
        Assert.Equal(new rgba_f(2, -.5f, .25f, .25f), original.Image.m[1, 2]);

        var export = Path.Combine(folder, "generated.png");
        Assert.True(panel.ExportSelected(export));
        var bytes = File.ReadAllBytes(export);
        Assert.False(panel.ExportSelected(export));
        Assert.Equal(bytes, File.ReadAllBytes(export));
        Assert.True(sobel.IsModified);

        panel.CloseDocument(smooth); // not selected
        Assert.Same(sobel, panel.SelectedDocument);
        Assert.Same(smooth, panel.PendingDiscard);
        panel.CancelDiscard();
        Assert.Equal(3, panel.Documents.Count);
        panel.CloseDocument(smooth);
        Draw();
        panel.ConfirmDiscard();
        Assert.Equal(2, panel.Documents.Count);
        Assert.Same(sobel, panel.SelectedDocument);
        panel.CloseDocument(sobel);
        panel.ConfirmDiscard();
        Assert.Same(original, panel.SelectedDocument);
        Draw();
        Assert.Equal(0, original.Image.LockCount);
        Assert.Equal(0, smooth.Image.LockCount);
        Assert.Equal(0, sobel.Image.LockCount);

        void Draw()
        {
            var plan = Assert.Single(panel.Host.Layout.Suggest((1000, 720)));
            panel.Host.Layout.Arrange(plan, (0, 0));
            using var bitmap = new SkiaSharp.SKBitmap(1000, 720);
            using var canvas = new SkiaSharp.SKCanvas(bitmap);
            panel.Host.OnDraw(canvas);
        }
    }

    private static void Complete(ImagePanel panel)
    {
        Assert.True(SpinWait.SpinUntil(() => { panel.AfterIdle(); return !panel.IsProcessing; }, TimeSpan.FromSeconds(10)));
    }

    [Fact]
    public void InterpolationCaptureRetainsBothSourcesAndCloseNegotiates()
    {
        int posted = 0;
        using var panel = new ImagePanel(new CrystalPanelServices { RequestClose = () => posted++ }, null, 3);
        Assert.True(panel.OnCloseRequested());
        Assert.True(panel.OpenPath(Image("a.png", 3, 2, new(1, 0, 0, .5f))));
        var a = panel.SelectedDocument!;
        Assert.True(panel.OpenPath(Image("b.png", 3, 2, new(0, 1, 0, .5f))));
        var b = panel.SelectedDocument!;
        var inspector = panel.Inspector;
        var smooth = (CrystalImageLab.Operations.SmoothOperation)inspector.Operations.Single(o => o.Id == "smooth");
        inspector.Select(smooth);
        Assert.Equal(ParameterEditorKind.IntegerStepper, inspector.EditorKind("radius"));
        smooth.Radius.Value = 16;
        inspector.Step("radius", 1); Assert.Equal(16, smooth.Radius.Value);
        inspector.Step("radius", -1); Assert.Equal(15, smooth.Radius.Value);
        inspector.EditText("radius", "-1"); Assert.NotNull(inspector.ValidationError);
        smooth.Radius.Value = 2; Assert.Null(inspector.ValidationError);
        var interpolate = (CrystalImageLab.Operations.InterpolateOperation)inspector.Operations.Single(o => o.Id == "interpolate");
        inspector.Select(interpolate);
        Assert.Equal(ParameterEditorKind.ActiveDocument, inspector.EditorKind("secondary"));
        inspector.CaptureActive("secondary");
        Assert.Same(b, interpolate.Secondary.Value);
        Assert.False(panel.ApplySelectedOperation()); // cannot blend the same document
        panel.SelectDocument(a);
        inspector.EditText("amount", "0.25");
        Assert.True(panel.ApplySelectedOperation());
        Assert.IsType<CrystalCatalystLibrary.net.CustomCrystalCursor>(panel.Host.Cursor);
        inspector.EditText("amount", "0.75");
        panel.CloseDocument(b); // capture retains b, inspector releases it
        Assert.Null(interpolate.Secondary.Value);
        panel.CloseDocument(a); // captured source survives logical closure
        Complete(panel);
        var result = panel.SelectedDocument!;
        Assert.Null(panel.Host.Cursor);
        Assert.NotSame(a.Image.m, result.Image.m);
        Assert.Equal(a.Image.m[0, 0].Interpolate(b.Image.m[0, 0], .25f), result.Image.m[0, 0]);
        Assert.False(panel.OnCloseRequested());
        Assert.True(panel.ClosePrompt);
        Assert.False(panel.OnCloseRequested());
        panel.KeepOpen();
        Assert.Same(result, panel.SelectedDocument);
        Assert.False(panel.OnCloseRequested());
        panel.ConfirmClose();
        Assert.Equal(1, posted);
        Assert.True(panel.OnCloseRequested());
    }

    [Fact]
    public void ConfirmCloseDuringProcessingWaitsAndSuppressesResult()
    {
        int posted = 0;
        using var panel = new ImagePanel(new CrystalPanelServices { RequestClose = () => posted++ }, null);
        Assert.True(panel.OpenPath(Image("busy.png", 3, 2, new(1, 0, 0, 1))));
        Assert.True(panel.ApplySelectedOperation());
        Assert.False(panel.OnCloseRequested());
        panel.ConfirmClose();
        Assert.False(panel.OnCloseRequested());
        Assert.Equal(0, posted);
        Complete(panel);
        Assert.Equal(1, posted);
        Assert.Single(panel.Documents);
        Assert.True(panel.OnCloseRequested());
    }

    [Fact]
    public void ParameterPresentationObservesNormalizedValuesAndWithdrawsSubscription()
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        var inspector = panel.Inspector;
        var op = (CrystalImageLab.Operations.SmoothOperation)inspector.Operations.Single(x => x.Id == "smooth");
        inspector.Select(op);
        int external = 2;
        op.Radius.Getter = () => external;
        op.Radius.Setter = v => external = Math.Min(v, 6);
        inspector.EditText("radius", "10");
        Assert.Equal(6, op.Radius.Value);
        Assert.Equal("6", inspector.EditorText("radius"));
        external = 3;
        op.Radius.Refresh();
        Assert.Equal("3", inspector.EditorText("radius"));
        inspector.Reset();
        Assert.Equal("2", inspector.EditorText("radius"));
        panel.Dispose();
        external = 4;
        op.Radius.Refresh(); // No callback into a disposed field/host.
        Assert.Equal(4, op.Radius.Value);
    }

    [Fact]
    public void IonOrbitHasStableHotspotAndTicksAcrossActivation()
    {
        using var orbit = new IonOrbit();
        var provider = orbit.Provider;
        int changes = 0;
        provider.CursorChanged += () => changes++;
        provider.CursorActivated(0);
        var (pixels, x, y) = provider.GetCustomCursor();
        Assert.Equal((16, 16), (x, y));
        Assert.Equal(33, pixels.width);
        Assert.Equal(33, pixels.height);
        provider.CursorTick(.2);
        Assert.True(changes > 0);
        var (_, nextX, nextY) = provider.GetCustomCursor();
        Assert.Equal((x, y), (nextX, nextY));
        provider.CursorDeactivated(.3);
        provider.CursorActivated(1);
        Assert.Equal(0, provider.AnimationTime);
        provider.CursorDeactivated(1.1);
    }
}
