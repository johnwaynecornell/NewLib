using CrystalSkia.net;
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
        var smooth = panel.SelectedDocument!;
        Assert.Null(smooth.SourcePath);
        Assert.True(smooth.IsModified);
        Assert.Contains("Smooth(0)", smooth.Title);
        Assert.NotSame(original.Image.m, smooth.Image.m);
        Assert.Equal(original.Image.m[1, 2], smooth.Image.m[1, 2]);
        inspector.Select(inspector.Operations.Single(op => op.Id == "sobel"));
        inspector.ChooseNext("direction");
        Assert.True(panel.ApplySelectedOperation());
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
}
