using System.Drawing;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using SkiaSharp;

namespace CrystalImageLab;

internal sealed class ImageViewport : ICrystalInteractionTarget
{
    private readonly ImageDocument document;
    private readonly Func<ImageDocument,bool>? canDrag;
    private readonly Action<ImageDocument,float,float>? drag;
    private SKRect bounds;
    private PointF? last;
    internal ImageViewport(ImageDocument document,Func<ImageDocument,bool>? canDrag=null,Action<ImageDocument,float,float>? drag=null)
    {
        this.document = document; this.canDrag=canDrag;this.drag=drag;
        Layout = new LayoutParticipant((o, size, _) => [new(o, size, "Image viewport")],
            (plan, at) => bounds = SKRect.Create(at.X, at.Y, plan.Size.Width, plan.Size.Height));
    }
    internal ILayoutParticipant Layout { get; }
    internal CrystalPresentation Presentation => new(Layout, Draw,this);
    public RectangleF Bounds {get=>new(bounds.Left,bounds.Top,bounds.Width,bounds.Height);
        set=>bounds=SKRect.Create(value.X,value.Y,value.Width,value.Height);}
    public bool AcceptsInput=>canDrag?.Invoke(document)==true;
    private SKRect ImageBounds()
    {
        var fitted=WorkingImage.Fit(bounds,document.Image.Width,document.Image.Height);
        float w=fitted.Width*document.Viewport.Zoom,h=fitted.Height*document.Viewport.Zoom;
        var pan=document.Viewport.Pan;
        return SKRect.Create(fitted.MidX-w/2+pan.X,fitted.MidY-h/2+pan.Y,w,h);
    }
    internal void Draw(SKCanvas canvas)
    {
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(bounds);
        var dest=ImageBounds();
        if(dest.Width<=0||dest.Height<=0||!float.IsFinite(dest.Width)||!float.IsFinite(dest.Height))return;
        WorkingImage.Draw(canvas, document.Image,dest);
        if(document.Viewport.TypesetPreview is {} preview)
        {
            using(var previewClip=new SKAutoCanvasRestore(canvas,true))
            {
                canvas.ClipRect(dest);
                var offset=document.Viewport.TypesetPreviewShift;
                var translated=SKRect.Create(dest.Left+dest.Width*offset.X,dest.Top+dest.Height*offset.Y,dest.Width,dest.Height);
                WorkingImage.Draw(canvas,preview,translated);
            }
            using var paint=new SKPaint{Color=Ion.Cyan,Style=SKPaintStyle.Stroke,StrokeWidth=1};
            canvas.DrawRect(dest,paint);
        }
    }
    public void PointerDown(PointF position,CrystalMouseButton button)
    {if(AcceptsInput&&button==CrystalMouseButton.Left)last=position;}
    public void PointerMove(PointF position)
    {
        if(!AcceptsInput){last=null;return;}
        if(last is {} p)
        {
            var d=ImageBounds();
            if(d.Width>0&&d.Height>0)drag?.Invoke(document,(position.X-p.X)/d.Width,(position.Y-p.Y)/d.Height);
            last=position;
        }
    }
    public void PointerUp(PointF position,CrystalMouseButton button){last=null;}
    public void CancelPointerCapture()=>last=null;
    public void OnIdle(double timeSeconds){}
    public void SetFocus(bool focused){if(!focused)last=null;}
    public void KeyDown(KeyCode key,bool shift,bool control){}
    public void TextInput(string text){}
}
