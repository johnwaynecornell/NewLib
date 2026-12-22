using System.Drawing;
using NewLib;
using SkiaSharp;

namespace CrystalKaleidoscope;

internal sealed class Studio : IDisposable
{
    internal StudioSettings Settings { get; } = new();
    internal SourceScene Scene { get; } = new();
    internal SourceRenderer Source { get; } = new();
    internal KaleidoscopeRenderer Renderer { get; } = new();
    internal Motion Motion { get; }
    internal bool Playing { get; set; } = true;
    private bool dirty = true, disposed;
    private double sourceElapsed;
    internal Studio()
    {
        Motion = new(Settings.Seed.Value ^ 0x4a9c);
        Regenerate();
        Settings.Seed.ValueChanged += SeedChanged;
        Settings.Shapes.ValueChanged += SourceChanged;
        Settings.Patterns.ValueChanged += SourceChanged;
        Settings.Palette.ValueChanged += SourceChanged;
        Settings.Custom.ValueChanged += SourceChanged;
    }
    private void SeedChanged(JWCEssentials.net.Binding.IParameter _) => Regenerate();
    private void SourceChanged(JWCEssentials.net.Binding.IParameter _)
    {
        Scene.Advance(0, Settings.Shapes.Value, Settings.Life.Value);
        dirty = true;
    }
    internal void Regenerate()
    {
        Scene.Regenerate(Settings.Seed.Value, Settings.Shapes.Value, Settings.Life.Value);
        dirty = true;
    }
    internal void ResetMotion() => Motion.Reset(Settings.Seed.Value ^ 0x4a9c);
    internal void Advance(double dt)
    {
        if (!Playing) return;
        Scene.Advance(dt, Settings.Shapes.Value, Settings.Life.Value);
        Motion.Advance(dt, Settings.Motion.Value);
        sourceElapsed += dt;
        if (sourceElapsed >= 1.0 / 15) { dirty = true; sourceElapsed %= 1.0 / 15; }
    }
    internal void EnsureSource()
    {
        if (!dirty) return;
        Source.Render(Scene, Settings);
        dirty = false;
    }
    internal void Draw(SKCanvas canvas, SKRect area)
    {
        EnsureSource();
        Renderer.Draw(canvas, area, Source.Tile, Settings.Optics.Value, Motion.Origin, Motion.Rotation,
            Settings.Color.Value, Settings.Multiplier.Value);
    }
    internal void Capture(string path, int width, int height)
    {
        if (width < 1 || height < 1 || (long)width * height > 16_000_000)
            throw new ArgumentOutOfRangeException(nameof(width), "Invalid capture dimensions.");
        using var bitmap = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        Draw(canvas, new(0, 0, width, height));
        canvas.Flush();
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100) ?? throw new IOException("PNG encoding failed.");
        // CreateNew guarantees a collision never changes an existing file.
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        data.SaveTo(stream);
    }
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        Settings.Seed.ValueChanged -= SeedChanged;
        Settings.Shapes.ValueChanged -= SourceChanged;
        Settings.Patterns.ValueChanged -= SourceChanged;
        Settings.Palette.ValueChanged -= SourceChanged;
        Settings.Custom.ValueChanged -= SourceChanged;
        Motion.EndDrag();
        Renderer.Dispose(); Source.Dispose();
    }
}
