using System.Drawing;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using NewLib;
using SkiaSharp;

namespace CrystalKaleidoscope;

internal sealed class ArtworkView : ICrystalSkia, ICrystalInteractionTarget, ICrystalInvalidation, ICrystalCursor
{
    private readonly Studio studio;
    private PointF lastPointer;
    private RectangleF bounds;
    internal ArtworkView(Studio studio)
    {
        this.studio = studio;
        Layout = new LayoutParticipant((o, s, _) => [new(o,s,"Artwork")],
            (p,at)=>Bounds=new(at.X,at.Y,p.Size.Width,p.Size.Height));
    }
    internal ILayoutParticipant Layout { get; }
    public RectangleF Bounds
    {
        get => bounds;
        set
        {
            if (bounds != value) studio.Motion.EndDrag();
            bounds = value;
        }
    }
    public CrystalCursorKind CursorKind => CrystalCursorKind.Standard;
    public CrystalCursor GetStandardCursor() => CrystalCursor.Move;
    public event Action? CursorChanged { add {} remove {} }
    public bool AcceptsInput => Bounds.Width > 0 && Bounds.Height > 0;
    public event Action? LayoutChanged { add {} remove {} }
    public event Action? RedrawRequested;
    public void OnDraw(SKCanvas canvas) => studio.Draw(canvas, new(Bounds.Left,Bounds.Top,Bounds.Right,Bounds.Bottom));
    private Pnt Fold(PointF p)
    {
        double scale = Math.Max(1,Math.Min(Bounds.Width, Bounds.Height));
        return Optics.Fold(new((p.X-Bounds.Width/2)/scale,(p.Y-Bounds.Height/2)/scale),
            studio.Settings.Optics.Value, studio.Motion.Rotation);
    }
    public void PointerDown(PointF p, CrystalMouseButton button)
    {
        if (button != CrystalMouseButton.Left || !AcceptsInput) return;
        lastPointer=p; studio.Motion.BeginDrag(Fold(p)); RedrawRequested?.Invoke();
    }
    public void PointerMove(PointF p)
    {
        if (!studio.Motion.Dragging) return;
        lastPointer=p; studio.Motion.Drag(Fold(p)); RedrawRequested?.Invoke();
    }
    public void PointerUp(PointF p, CrystalMouseButton button)
    {
        if (button != CrystalMouseButton.Left || !studio.Motion.Dragging) return;
        PointerMove(p); CancelPointerCapture();
    }
    internal void OpticsChanged() => studio.Motion.Rebase(Fold(lastPointer));
    public void CancelPointerCapture() { studio.Motion.EndDrag(); RedrawRequested?.Invoke(); }
    public void SetFocus(bool focused) { if (!focused) CancelPointerCapture(); }
    public void OnIdle(double seconds) {}
    public void KeyDown(KeyCode key,bool shift,bool control) {}
    public void TextInput(string text) {}
}
