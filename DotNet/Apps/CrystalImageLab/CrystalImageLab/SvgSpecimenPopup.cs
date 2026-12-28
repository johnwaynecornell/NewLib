using System.Drawing;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using NewLib_Skia;
using CrystalImageLab.Operations;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Borrowed row presentations with owned, cached original specimen geometry.</summary>
internal sealed class SvgSpecimenPopup : ICrystalSkia, ICrystalInteractionTarget, ICrystalInvalidation, IDisposable
{
    private readonly AnsiSkiaRenderer renderer;
    private readonly CrystalPopupHost popup = new() { BackdropColor = Color.FromArgb(176, 0, 0, 0) };
    private readonly SKColor accent, foreground;
    private readonly CrystalList list;
    private readonly CrystalListSelection selection = new();
    private readonly Dictionary<ICrystalListSelectable, string> values = new();
    private Action<string>? accept;
    private string? chosen;
    private RectangleF bounds;
    private readonly List<SvgPathGeometry> previews = [];
    public bool Visible => popup.IsVisible;
    public ILayoutParticipant Layout { get; }
    public event Action? LayoutChanged;
    public event Action? RedrawRequested;

    public SvgSpecimenPopup(AnsiSkiaRenderer renderer, CrystalListStyle? style = null, SKColor? foreground = null)
    {
        this.renderer = renderer;
        var appearance = style ?? CrystalListStyle.Default;
        accent = appearance.Current;
        this.foreground = foreground ?? SKColors.White;
        popup.BorderColor = Color.FromArgb(accent.Alpha, accent.Red, accent.Green, accent.Blue);
        var items = new CrystalListSource();
        foreach (var specimen in SvgSpecimens.All)
        {
            var geometry=SvgPathGeometry.Parse(specimen.Markup);
            previews.Add(geometry);
            RectangleF area=default;
            var presentation=new LayoutParticipant((o,size,_)=>[new(o,size,specimen.Name)],
                (p,at)=>area=new(at.X,at.Y,p.Size.Width,p.Size.Height));
            var item=CrystalListItem.BorrowSelectable(LayoutFulfillment.FixedHeight(56),()=>true,
                new CrystalPresentation(presentation,c=>DrawRow(c,area,specimen,geometry)));
            values.Add(item,specimen.Markup);items.Add(item);
        }
        list = new(items) { Selection = selection, Style = appearance };
        list.RedrawRequested += Redraw;
        selection.SelectionChanged += SelectionChanged;
        popup.Closed += _ =>
        {
            accept = null; chosen = null;
            LayoutChanged?.Invoke();
            Redraw();
        };
        Layout = new LayoutParticipant((o, size, _) => [new(o, size, "SVG specimens popup")],
            (p, at) => Bounds = new(at.X, at.Y, p.Size.Width, p.Size.Height));
    }

    public void Show(Action<string> result)
    {
        if (Visible) popup.Cancel();
        selection.ClearSelection(); chosen = null;
        accept = result;
        list.Bounds = new(0, 0, 360, 380);
        popup.Show(list, bounds.Width > 0 ? bounds : new RectangleF(0, 0, 640, 480));
        LayoutChanged?.Invoke();
        Redraw();
    }

    public void Cancel() => popup.Cancel();
    private void SelectionChanged()
    {
        if (selection.Selections.FirstOrDefault() is { } item) chosen = values[item];
    }
    private void Finish()
    {
        if (chosen is not { } color || !Visible) return;
        var callback = accept;
        popup.Accept();
        callback?.Invoke(color);
    }
    public RectangleF Bounds
    {
        get => bounds;
        set
        {
            bounds = value;
            if (!Visible) return;
            float width = Math.Min(360, value.Width * .85f), height = Math.Min(380, value.Height * .80f);
            popup.SetLayout(value, new(value.X + (value.Width - width) / 2, value.Y + (value.Height - height) / 2, width, height));
        }
    }

    public bool AcceptsInput => Visible;
    public void OnDraw(SKCanvas canvas)
    {
        if (!Visible) return;
        popup.OnDraw(canvas);
        using var font = new SKFont(renderer.GetTypeface(renderer.FontFamily), 13);
        using var paint = new SKPaint { Color = accent, IsAntialias = true };
        canvas.DrawText("SVG specimens · click or Space · Esc to cancel", popup.Bounds.Left, popup.Bounds.Top - 5, font, paint);
    }

    private void DrawRow(SKCanvas canvas, RectangleF r, SvgSpecimens.Specimen specimen, SvgPathGeometry geometry)
    {
        using var paint=new SKPaint{Color=accent,IsAntialias=true,Style=SKPaintStyle.Stroke};
        using(var restore=new SKAutoCanvasRestore(canvas,true))
        {
            float size=Math.Min(48,r.Height-8);
            canvas.ClipRect(new SKRect(r.Left+4,r.Top+4,r.Left+4+size,r.Top+4+size));
            var b=geometry.ReferenceBounds;
            float factor=size/Math.Max(b.Width,b.Height);
            canvas.Translate(r.Left+4+size/2,r.Top+r.Height/2);
            canvas.Scale(factor);canvas.Translate(-b.MidX,-b.MidY);
            paint.StrokeWidth=1.3f/factor;
            foreach(var (path,_) in geometry.Elements)canvas.DrawPath(path,paint);
        }
        using var font=new SKFont(renderer.GetTypeface(renderer.FontFamily),13);
        paint.Style=SKPaintStyle.Fill;paint.Color=foreground;
        canvas.DrawText(specimen.Name,r.Left+62,r.Top+r.Height/2+3,font,paint);
        if(specimen.Open)
        {
            paint.Color=Ion.Secondary;
            using var small=new SKFont(renderer.GetTypeface(renderer.FontFamily),10);
            canvas.DrawText("Centerline suggested",r.Left+62,r.Top+r.Height/2+16,small,paint);
        }
    }

    private PointF Absolute(PointF p) => new(p.X + bounds.X, p.Y + bounds.Y);
    public void PointerDown(PointF p, CrystalMouseButton button)
    {
        var point = Absolute(p);
        if (!popup.Bounds.Contains(point) && button == CrystalMouseButton.Left) { Cancel(); return; }
        popup.PointerDown(point, button); Finish();
    }
    public void PointerMove(PointF p) => popup.PointerMove(Absolute(p));
    public void PointerUp(PointF p, CrystalMouseButton button) { popup.PointerUp(Absolute(p), button); Finish(); }
    public void SetFocus(bool focused) => popup.SetFocus(focused);
    public void CancelPointerCapture() => ((ICrystalInteractionTarget)popup).CancelPointerCapture();
    public void KeyDown(KeyCode key, bool shift, bool control)
    {
        popup.KeyDown(key == KeyCode.Enter ? KeyCode.Space : key, shift, control);
        Finish();
    }
    public void TextInput(string text) => popup.TextInput(text);
    public void OnIdle(double timeSeconds) => popup.OnIdle(timeSeconds);
    private void Redraw() => RedrawRequested?.Invoke();
    public void Dispose()
    {
        Cancel();
        selection.SelectionChanged -= SelectionChanged;
        list.RedrawRequested -= Redraw;
        list.Dispose();
        foreach(var geometry in previews)geometry.Dispose();
        previews.Clear();
    }
}
