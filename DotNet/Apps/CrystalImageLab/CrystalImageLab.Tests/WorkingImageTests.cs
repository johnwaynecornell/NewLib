using NewLib;
using NewLib_Skia;
using SkiaSharp;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class WorkingImageTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "CrystalImageLab-" + Guid.NewGuid().ToString("N"));

    public WorkingImageTests() => Directory.CreateDirectory(folder);
    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public void FloatBitmapViewHasCorrectChannelsStrideAndLifetime()
    {
        var image = new FEisel(3, 2);
        image.m[1, 2] = new rgba_f(1.25f, -0.25f, .12345678f, .5f);
        PixDataEisel.WithBitmapView(image, bitmap =>
        {
            Assert.Equal(SKColorType.RgbaF32, bitmap.ColorType);
            Assert.Equal(SKAlphaType.Unpremul, bitmap.AlphaType);
            Assert.Equal(48, bitmap.RowBytes);
            Assert.Equal(3, bitmap.Width);
            Assert.Equal(2, bitmap.Height);
            Assert.Equal(1, image.LockCount);
            var sample = new float[4];
            System.Runtime.InteropServices.Marshal.Copy(bitmap.GetPixels() + 80, sample, 0, 4);
            Assert.Equal(new[] { 1.25f, -.25f, .12345678f, .5f }, sample);
        }, SKAlphaType.Unpremul);
        Assert.Equal(0, image.LockCount);
        Assert.Throws<InvalidOperationException>(() =>
            PixDataEisel.WithBitmapView(image, (Action<SKBitmap>)(_ => throw new InvalidOperationException()), SKAlphaType.Unpremul));
        Assert.Equal(0, image.LockCount);
    }

    [Fact]
    public void PngRoundTripIsStraightAlphaAndDoesNotModifyWorkingImage()
    {
        var image = new FEisel(3, 2);
        image.m[0, 0] = new rgba_f(1, 0, 0, .5f);
        image.m[0, 2] = new rgba_f(0, 0, 1, 1);
        image.m[1, 0] = new rgba_f(0, 1, 0, 1);
        var extended = new rgba_f(1.5f, -.25f, .12345678f, 1);
        image.m[1, 2] = extended;
        string file = Path.Combine(folder, "test.png");
        WorkingImage.SavePng(image, file);
        Assert.Equal(extended, image.m[1, 2]);
        Assert.Equal(0, image.LockCount);

        var read = WorkingImage.Open(file);
        Assert.Equal(3, read.Width);
        Assert.Equal(2, read.Height);
        Assert.Equal("rgba:float32", read.PixelFormat);
        AssertNear(new rgba_f(1, 0, 0, 128 / 255f), read.m[0, 0]);
        AssertNear(new rgba_f(0, 0, 1, 1), read.m[0, 2]);
        AssertNear(new rgba_f(0, 1, 0, 1), read.m[1, 0]);
        AssertNear(new rgba_f(1, 0, 31 / 255f, 1), read.m[1, 2]);
        Assert.Equal(0, read.LockCount);
    }

    [Fact]
    public void DrawRespectsAlphaAndDoesNotChangeWorkingPixels()
    {
        var image = new FEisel(2, 1);
        image.m[0, 0] = new rgba_f(1, 0, 0, .5f);
        image.m[0, 1] = new rgba_f(0, 1, 0, 1);
        using var target = new SKBitmap(new SKImageInfo(2, 1, SKColorType.Rgba8888, SKAlphaType.Premul));
        using (var canvas = new SKCanvas(target))
        {
            canvas.Clear(SKColors.Black);
            WorkingImage.Draw(canvas, image, SKRect.Create(2, 1));
        }
        var red = target.GetPixel(0, 0);
        Assert.InRange(red.Red, (byte)126, (byte)129);
        Assert.Equal((byte)0, red.Green);
        Assert.Equal(SKColors.Lime, target.GetPixel(1, 0));
        Assert.Equal(new rgba_f(1, 0, 0, .5f), image.m[0, 0]);
        Assert.Equal(0, image.LockCount);
    }

    [Fact]
    public void FitCentersWithoutDistortion()
    {
        Assert.Equal(SKRect.Create(0, 25, 100, 50), WorkingImage.Fit(SKRect.Create(100, 100), 6, 3));
        Assert.Equal(SKRect.Create(35, 20, 50, 100), WorkingImage.Fit(SKRect.Create(10, 20, 100, 100), 3, 6));
        Assert.Equal(SKRect.Empty, WorkingImage.Fit(SKRect.Empty, 3, 6));
    }

    [Fact]
    public void InvalidInputAndOutputAreReported()
    {
        string file = Path.Combine(folder, "bad.png");
        File.WriteAllText(file, "not an image");
        Assert.Throws<IOException>(() => WorkingImage.Open(file));
        Assert.Throws<ArgumentException>(() => WorkingImage.SavePng(new FEisel(1, 1), Path.Combine(folder, "bad.jpg")));
    }

    [Fact]
    public void SavePngRefusesExistingFileWithoutChangingIt()
    {
        string file = Path.Combine(folder, "existing.png");
        byte[] original = { 1, 3, 5, 7 };
        File.WriteAllBytes(file, original);

        var error = Assert.Throws<IOException>(() => WorkingImage.SavePng(new FEisel(2, 1), file));
        Assert.Contains("already exists", error.Message);
        Assert.Equal(original, File.ReadAllBytes(file));
        Assert.Equal(new[] { file }, Directory.GetFiles(folder));
    }

    [Fact]
    public void SavingAgainRequiresAnUnusedOutputPath()
    {
        string file = Path.Combine(folder, "export.png");
        var image = new FEisel(1, 1);
        image.m[0, 0] = new rgba_f(1, 0, 0, 1);
        WorkingImage.SavePng(image, file);
        byte[] original = File.ReadAllBytes(file);

        image.m[0, 0] = new rgba_f(0, 1, 0, 1);
        Assert.Throws<IOException>(() => WorkingImage.SavePng(image, file));
        Assert.Equal(original, File.ReadAllBytes(file));
        Assert.Equal(new[] { file }, Directory.GetFiles(folder));

        string next = Path.Combine(folder, "export-2.png");
        WorkingImage.SavePng(image, next);
        AssertNear(image.m[0, 0], WorkingImage.Open(next).m[0, 0]);
    }

    private static void AssertNear(rgba_f expected, rgba_f actual)
    {
        Assert.InRange(Math.Abs(expected.r - actual.r), 0, .003f);
        Assert.InRange(Math.Abs(expected.g - actual.g), 0, .003f);
        Assert.InRange(Math.Abs(expected.b - actual.b), 0, .003f);
        Assert.InRange(Math.Abs(expected.a - actual.a), 0, .003f);
    }
}
