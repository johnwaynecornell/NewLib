using NewLib_Crystal;
using System.Drawing;
using CrystalImageLab.Operations;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Geometric preview of the actual canvas and source placement, without image resampling.</summary>
internal sealed class ResizePreview : ICrystalOperationPreview
{
    private readonly ResizeOperation operation;
    private readonly AspectParameterPair aspect;
    private readonly AnsiSkiaRenderer renderer;
    private RectangleF bounds;
    internal ResizeGeometry Geometry { get; private set; }
    internal int Revision { get; private set; }
    public ILayoutParticipant Layout { get; }
    public event Action? LayoutChanged { add { } remove { } }
    public event Action? RedrawRequested;

    internal ResizePreview(ResizeOperation operation, AspectParameterPair aspect, AnsiSkiaRenderer renderer)
    {
        this.operation = operation; this.aspect = aspect; this.renderer = renderer;
        Geometry = new(aspect.SourceWidth, aspect.SourceHeight, 1, 1, ResizePlacement.Stretch);
        Layout = new LayoutParticipant((o, s, orientation) => [new(o, s, "Resize geometry", orientation)],
            (p, at) => bounds = new(at.X, at.Y, p.Size.Width, p.Size.Height));
        foreach (var p in operation.Parameters) p.ValueChanged += Changed;
        aspect.Changed += Refresh;
        Refresh();
    }
    private void Changed(IParameter p) => Refresh();
    public void SetAspect(float _) => Refresh();
    private void Refresh()
    {
        if (operation.SizeError is not null) return;
        Geometry = new(aspect.SourceWidth, aspect.SourceHeight, operation.Width.Value, operation.Height.Value, operation.Placement.Value);
        Revision++;
        RedrawRequested?.Invoke();
    }

    public void Draw(SKCanvas canvas)
    {
        if (bounds.Width < 10 || bounds.Height < 20) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        var area = new SKRect(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom);
        canvas.ClipRect(area);
        using var paint = new SKPaint { Color = Ion.Obsidian, IsAntialias = true };
        canvas.DrawRect(area, paint);
        using var font = new SKFont(renderer.GetTypeface(Ion.Family), 11);
        paint.Color = Ion.Secondary;
        var g = Geometry;
        canvas.DrawText($"{g.SourceWidth}×{g.SourceHeight} → {g.Width}×{g.Height} · {g.Placement}", area.Left + 5, area.Top + 13, font, paint);
        var available = new SKRect(area.Left + 6, area.Top + 21, area.Right - 6, area.Bottom - 6);
        if (available.Width <= 0 || available.Height <= 0) return;
        // Fit the full virtual source outline for Fill so the cropped region is visible.
        double extentW = Math.Max(g.Width, (double)g.ContentWidth * g.SourceWidth / g.CropWidth);
        double extentH = Math.Max(g.Height, (double)g.ContentHeight * g.SourceHeight / g.CropHeight);
        float scale = (float)Math.Min(available.Width / extentW, available.Height / extentH);
        var output = SKRect.Create(available.MidX - g.Width * scale / 2, available.MidY - g.Height * scale / 2, g.Width * scale, g.Height * scale);
        var content = SKRect.Create(output.Left + g.Left * scale, output.Top + g.Top * scale, g.ContentWidth * scale, g.ContentHeight * scale);
        // Full virtual source bounds, even when Fill crops part of it.
        double sx = content.Width / g.CropWidth, sy = content.Height / g.CropHeight;
        double sourceLeft = content.Left - g.SourceLeft * sx, sourceTop = content.Top - g.SourceTop * sy;
        if (g.Placement == ResizePlacement.Fill)
        {
            var fullSource = new SKRect((float)sourceLeft, (float)sourceTop,
                (float)(sourceLeft + g.SourceWidth * sx), (float)(sourceTop + g.SourceHeight * sy));
            paint.Color = Ion.Graphite; canvas.DrawRect(fullSource, paint);
            paint.Style = SKPaintStyle.Stroke; paint.StrokeWidth = 1; paint.Color = Ion.Violet;
            using var dash = SKPathEffect.CreateDash([4, 3], 0);
            paint.PathEffect = dash;
            canvas.DrawRect(fullSource, paint);
            paint.PathEffect = null; paint.Style = SKPaintStyle.Fill;
        }
        ColorParameterEditor.DrawSwatch(canvas, output, g.Placement == ResizePlacement.Fit ? operation.BorderColor.Value : default);
        using (new SKAutoCanvasRestore(canvas, true))
        {
            canvas.ClipRect(content);
            paint.Color = Ion.Graphite; canvas.DrawRect(content, paint);
            paint.Style = SKPaintStyle.Stroke; paint.StrokeWidth = 1;
            for (int i = 0; i <= 8; i++)
            {
                paint.Color = Ion.Cyan;
                float x = (float)(sourceLeft + g.SourceWidth * sx * i / 8);
                canvas.DrawLine(x, content.Top, x, content.Bottom, paint);
                paint.Color = Ion.Violet;
                float y = (float)(sourceTop + g.SourceHeight * sy * i / 8);
                canvas.DrawLine(content.Left, y, content.Right, y, paint);
            }
            // Reference circle in source pixel units, showing anisotropic stretch.
            double radius = Math.Min(g.SourceWidth, g.SourceHeight) * .32;
            float cx = (float)(sourceLeft + g.SourceWidth * sx / 2), cy = (float)(sourceTop + g.SourceHeight * sy / 2);
            paint.Color = Ion.Foreground;
            canvas.DrawOval(new SKRect(cx - (float)(radius * sx), cy - (float)(radius * sy), cx + (float)(radius * sx), cy + (float)(radius * sy)), paint);
        }
        paint.Style = SKPaintStyle.Stroke; paint.Color = Ion.Cyan;
        canvas.DrawRect(output, paint);
        if (g.Placement == ResizePlacement.Fit) { paint.Color = Ion.Violet; canvas.DrawRect(content, paint); }
    }

    public void Dispose()
    {
        foreach (var p in operation.Parameters) p.ValueChanged -= Changed;
        aspect.Changed -= Refresh;
        RedrawRequested = null;
    }
}
