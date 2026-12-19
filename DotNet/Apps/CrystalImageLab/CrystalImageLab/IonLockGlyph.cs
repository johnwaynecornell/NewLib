using SkiaSharp;

namespace CrystalImageLab;

internal static class IonLockGlyph
{
    internal static SKImage Create(bool linked)
    {
        using var bitmap = new SKBitmap(28, 28, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.Transparent);
        using var line = new SKPaint
        {
            IsAntialias = true, Color = linked ? Ion.Cyan : Ion.Violet,
            Style = SKPaintStyle.Stroke, StrokeWidth = 2.1f, StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round
        };
        using var shackle = new SKPath();
        if (linked)
        {
            shackle.MoveTo(9, 12); shackle.LineTo(9, 8);
            shackle.CubicTo(9, 1, 19, 1, 19, 8); shackle.LineTo(19, 12);
        }
        else
        {
            shackle.MoveTo(9, 12); shackle.LineTo(9, 8);
            shackle.CubicTo(9, 1, 19, 1, 19, 8);
        }
        canvas.DrawPath(shackle, line);
        using var fill = new SKPaint { IsAntialias = true, Color = Ion.Obsidian };
        var body = new SKRoundRect(new SKRect(5.5f, 12, 22.5f, 25), 3, 3);
        using (body)
        {
            canvas.DrawRoundRect(body, fill);
            canvas.DrawRoundRect(body, line);
        }
        canvas.DrawCircle(14, 17.5f, 1, line);
        canvas.DrawLine(14, 19, 14, 21, line);
        return SKImage.FromBitmap(bitmap);
    }
}
