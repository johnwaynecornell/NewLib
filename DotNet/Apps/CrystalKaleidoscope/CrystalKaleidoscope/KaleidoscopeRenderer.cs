using NewLib;
using SkiaSharp;

namespace CrystalKaleidoscope;

/// <summary>One tiled source, one canonical wedge repeated with inverse sector transforms.</summary>
internal sealed class KaleidoscopeRenderer : IDisposable
{
    private readonly SKPaint paint = new() { IsAntialias = false };
    private readonly SKPath wedge = new();
    private bool disposed;

    internal void Draw(SKCanvas canvas, SKRect area, SKBitmap tile, OpticalSettings settings,
        Pnt origin, double rotation, ColorSettings color, rgba_f multiplier)
    {
        if (area.Width <= 0 || area.Height <= 0) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(area);
        canvas.Translate(area.MidX, area.MidY);
        // Logical coordinates are tile widths; using the shorter axis preserves circles.
        float scale = Math.Min(area.Width, area.Height) * settings.Magnification;
        canvas.Scale(scale, scale);
        float radius = MathF.Sqrt(area.Width * area.Width + area.Height * area.Height) / scale + 1;
        double angle = settings.SectorAngle;
        // A sector of 180° is valid; an arc rather than a triangle is required.
        wedge.Reset();
        wedge.MoveTo(0, 0);
        wedge.LineTo(radius, 0);
        wedge.ArcTo(new SKRect(-radius, -radius, radius, radius), 0, (float)(angle * 180 / Math.PI), false);
        wedge.Close();
        Pnt wrapped = Optics.Wrap(origin);
        using var shader = tile.ToShader(SKShaderTileMode.Repeat, SKShaderTileMode.Repeat,
            new SKSamplingOptions(SKFilterMode.Linear));
        using var filter = ColorFilter(color, multiplier);
        paint.Shader = shader;
        paint.ColorFilter = filter;
        try
        {
            for (int i = 0; i < settings.Sectors; i++)
            {
                var (theta, reflected) = Optics.Sector(settings, i);
                canvas.Save();
                canvas.RotateRadians((float)theta);
                if (reflected) canvas.Scale(1, -1);
                // Hard clip ownership avoids alpha seams along reflective boundaries.
                canvas.ClipPath(wedge, SKClipOperation.Intersect, false);
                canvas.RotateRadians((float)(-Math.Tau * Optics.Mod(settings.SourceTurns + rotation, 1)));
                canvas.Translate(-(float)wrapped.X, -(float)wrapped.Y);
                canvas.Scale(1f / tile.Width, 1f / tile.Height);
                canvas.DrawPaint(paint);
                canvas.Restore();
            }
        }
        finally { paint.Shader = null; paint.ColorFilter = null; }
    }

    internal static SKColorFilter? ColorFilter(ColorSettings settings, rgba_f gain)
    {
        if (!settings.Enabled || (Optics.Mod(settings.Hue,1) == 0 && settings.Saturation == 1 &&
            gain.r == 1 && gain.g == 1 && gain.b == 1)) return null;
        // Standard luminance-preserving hue matrix then saturation, then channel gain.
        double c = Math.Cos(Math.Tau * Optics.Mod(settings.Hue,1)), s = Math.Sin(Math.Tau * Optics.Mod(settings.Hue,1));
        double[,] h = {
            { .213+.787*c-.213*s, .715-.715*c-.715*s, .072-.072*c+.928*s },
            { .213-.213*c+.143*s, .715+.285*c+.140*s, .072-.072*c-.283*s },
            { .213-.213*c-.787*s, .715-.715*c+.715*s, .072+.928*c+.072*s }
        };
        double[] l = [.213,.715,.072];
        float[] g = [gain.r,gain.g,gain.b];
        float[] matrix = new float[20];
        for (int i=0;i<3;i++)
        for (int j=0;j<3;j++)
        {
            double value=0;
            for (int k=0;k<3;k++)
                value += ((i==k?settings.Saturation:0)+(1-settings.Saturation)*l[k])*h[k,j];
            matrix[i*5+j]=(float)(value*g[i]);
        }
        matrix[18]=1;
        return SKColorFilter.CreateColorMatrix(matrix);
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        paint.Dispose(); wedge.Dispose();
    }
}
