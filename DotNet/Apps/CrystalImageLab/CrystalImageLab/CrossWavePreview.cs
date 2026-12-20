using System.Drawing;
using CrystalCatalystLibrary.net;
using CrystalImageLab.Operations;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using SkiaSharp;

namespace CrystalImageLab;

internal interface ICrystalOperationPreview : ICrystalInvalidation, IDisposable
{
    ILayoutParticipant Layout { get; }
    void Draw(SKCanvas canvas);
    void SetAspect(float aspect);
}

/// <summary>Draws the deformed destination sampling grid in source coordinates, not an inverse warp.</summary>
internal sealed class CrossWavePreview : ICrystalOperationPreview
{
    private readonly CrossWaveOperation operation;
    private readonly AnsiSkiaRenderer renderer;
    private RectangleF bounds;
    private float aspect = 1;
    private CrossWave mapping;
    internal int Revision { get; private set; }
    internal CrossWave Mapping => mapping;
    public ILayoutParticipant Layout { get; }
    public event Action? LayoutChanged { add { } remove { } } // Always accepts the offered space.
    public event Action? RedrawRequested;

    internal CrossWavePreview(CrossWaveOperation operation, AnsiSkiaRenderer renderer)
    {
        this.operation = operation;
        this.renderer = renderer;
        mapping = operation.Parameters.All(p => p.Validate(p.UntypedValue) is null) ? operation.Mapping : new CrossWave();
        Layout = new LayoutParticipant((o, size, orientation) => [new(o, size, "CrossWave sampling grid", orientation)],
            (p, at) => bounds = new(at.X, at.Y, p.Size.Width, p.Size.Height));
        foreach (var parameter in operation.Parameters) parameter.ValueChanged += Changed;
    }

    private void Changed(IParameter parameter)
    {
        // Invalid external values or text drafts cannot enter the geometry.
        if (operation.Parameters.Any(p => p.Validate(p.UntypedValue) is not null)) return;
        mapping = operation.Mapping;
        Revision++;
        RedrawRequested?.Invoke();
    }

    public void SetAspect(float value)
    {
        if (!float.IsFinite(value) || value <= 0 || value == aspect) return;
        aspect = value;
        RedrawRequested?.Invoke();
    }

    public void Draw(SKCanvas canvas)
    {
        if (bounds.Width < 8 || bounds.Height < 16) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        var area = new SKRect(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
        canvas.ClipRect(area);
        using var paint = new SKPaint { IsAntialias = true, Color = Ion.Obsidian };
        canvas.DrawRoundRect(area, 3, 3, paint);
        using var font = new SKFont(renderer.GetTypeface(Ion.Family), 11);
        paint.Color = Ion.Secondary;
        canvas.DrawText("Sampling grid · destination → source", area.Left + 5, area.Top + 13, font, paint);
        var available = new SKRect(area.Left + 5, area.Top + 18, area.Right - 5, area.Bottom - 5);
        if (available.Width <= 0 || available.Height <= 0) return;
        double ax = Math.Abs(mapping.AmplitudeX), ay = Math.Abs(mapping.AmplitudeY);
        double sx = Math.Min(available.Width / (1 + 2 * ax), available.Height * aspect / (1 + 2 * ay));
        double sy = sx / aspect;
        SKPoint Point(double u, double v) => new((float)(available.MidX + (u - .5) * sx),
            (float)(available.MidY + (v - .5) * sy));
        var top = Point(0, 0); var bottom = Point(1, 1);
        paint.Style = SKPaintStyle.Stroke; paint.StrokeWidth = 1; paint.Color = Ion.Border;
        canvas.DrawRect(new SKRect(top.X, top.Y, bottom.X, bottom.Y), paint);
        // A fixed bounded number of segments; even the shortest permitted period has ~13 samples.
        for (int axis = 0; axis < 2; axis++)
        {
            paint.Color = axis == 0 ? Ion.Cyan : Ion.Violet;
            using var path = new SKPath();
            for (int line = 0; line <= 8; line++)
            for (int i = 0; i <= 256; i++)
            {
                double t = i / 256.0, c = line / 8.0;
                var (u, v) = axis == 0 ? mapping.MapNormalized(t, c) : mapping.MapNormalized(c, t);
                var p = Point(u, v);
                if (i == 0) path.MoveTo(p); else path.LineTo(p);
            }
            canvas.DrawPath(path, paint);
        }
    }

    public void Dispose()
    {
        foreach (var parameter in operation.Parameters) parameter.ValueChanged -= Changed;
        RedrawRequested = null;
    }
}
