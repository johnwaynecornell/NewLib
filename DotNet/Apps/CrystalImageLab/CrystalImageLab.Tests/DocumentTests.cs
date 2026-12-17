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
}
