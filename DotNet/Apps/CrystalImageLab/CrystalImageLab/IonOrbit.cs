using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>UI-thread-only reusable frame, borrowed by Crystal until the next cursor presentation.</summary>
internal sealed class IonOrbit : IDisposable
{
    private SKBitmap? bitmap;
    private PixData pixels;
    internal CustomCrystalCursor Provider { get; }
    internal IonOrbit()
    {
        Provider = new CustomCrystalCursor(Render) { TickInterval = 1.0 / 24 };
        Provider.OnCursorTick = (cursor, _) => cursor.Invalidate();
    }

    private (PixData, int, int) Render()
    {
        const int center = 16;
        if (bitmap is null)
        {
            bitmap = new SKBitmap(new SKImageInfo(33, 33, SKColorType.Rgba8888, SKAlphaType.Premul));
            pixels = bitmap.ToPixDataView();
        }
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Transparent);
        canvas.Translate(center, center);
        using var paint = new SKPaint { IsAntialias = true, Color = Ion.Obsidian, Style = SKPaintStyle.Stroke, StrokeWidth = 4, StrokeCap = SKStrokeCap.Round };
        canvas.DrawCircle(0, 0, 11, paint);
        canvas.RotateDegrees((float)(Provider.AnimationTime * 230 % 360));
        paint.StrokeWidth = 2.5f;
        paint.Color = Ion.Cyan;
        canvas.DrawArc(new SKRect(-11, -11, 11, 11), 0, 105, false, paint);
        paint.Color = Ion.Violet;
        canvas.DrawArc(new SKRect(-11, -11, 11, 11), 180, 105, false, paint);
        paint.Style = SKPaintStyle.Fill;
        paint.Color = Ion.Obsidian;
        canvas.DrawCircle(0, 0, 3.5f, paint);
        paint.Color = SKColors.White;
        canvas.DrawCircle(0, 0, 1.5f, paint);
        canvas.Flush();
        return (pixels, center, center);
    }

    public void Dispose()
    {
        if (bitmap is null) return;
        pixels.Dispose();
        bitmap.Dispose();
        bitmap = null;
    }
}
