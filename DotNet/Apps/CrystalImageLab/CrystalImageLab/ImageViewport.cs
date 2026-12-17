using CrystalLayout;
using CrystalSkia.net;
using SkiaSharp;

namespace CrystalImageLab;

internal sealed class ImageViewport
{
    private readonly ImageDocument document;
    private SKRect bounds;
    internal ImageViewport(ImageDocument document)
    {
        this.document = document;
        Layout = new LayoutParticipant((o, size, _) => [new(o, size, "Image viewport")],
            (plan, at) => bounds = SKRect.Create(at.X, at.Y, plan.Size.Width, plan.Size.Height));
    }

    internal ILayoutParticipant Layout { get; }
    internal CrystalPresentation Presentation => new(Layout, Draw);

    internal void Draw(SKCanvas canvas)
    {
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(bounds);
        var image = document.Image;
        var fitted = WorkingImage.Fit(bounds, image.Width, image.Height);
        float zoom = document.Viewport.Zoom;
        if (fitted.Width <= 0 || fitted.Height <= 0 || !float.IsFinite(zoom) || zoom <= 0) return;
        float w = fitted.Width * zoom, h = fitted.Height * zoom;
        var pan = document.Viewport.Pan;
        WorkingImage.Draw(canvas, image, SKRect.Create(fitted.MidX - w / 2 + pan.X, fitted.MidY - h / 2 + pan.Y, w, h));
    }
}
