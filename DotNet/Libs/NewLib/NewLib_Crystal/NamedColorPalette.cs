using System.Drawing;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using NewLib;
using SkiaSharp;

namespace NewLib_Crystal;

/// <summary>Presentation-only adapter from HtmlColors to a scrollable CrystalList popup.
/// A selection returns a whole RGBA value; the parameter itself knows nothing about popups.</summary>
public sealed class NamedColorPalette : ICrystalSkia, ICrystalInteractionTarget, ICrystalInvalidation, IDisposable
{
    private readonly AnsiSkiaRenderer renderer;
    private readonly CrystalPopupHost popup = new() { BackdropColor = Color.FromArgb(176, 0, 0, 0) };
    private readonly SKColor accent, foreground;
    private readonly CrystalList list;
    private readonly CrystalListSelection selection = new();
    private readonly Dictionary<ICrystalListSelectable, rgba_f> values = new();
    private Action<rgba_f>? accept;
    private rgba_f? chosen;
    private RectangleF bounds;
    public bool Visible => popup.IsVisible;
    public ILayoutParticipant Layout { get; }
    public event Action? LayoutChanged;
    public event Action? RedrawRequested;

    public NamedColorPalette(AnsiSkiaRenderer renderer, CrystalListStyle? style = null, SKColor? foreground = null)
    {
        this.renderer = renderer;
        var appearance = style ?? CrystalListStyle.Default;
        accent = appearance.Current;
        this.foreground = foreground ?? SKColors.White;
        popup.BorderColor = Color.FromArgb(accent.Alpha, accent.Red, accent.Green, accent.Blue);
        var items = new CrystalListSource();
        foreach (string name in HtmlColors.Colors.Distinct().OrderBy(n => n, StringComparer.Ordinal))
        {
            rgba_f color = HtmlColors.GetColor(name);
            RectangleF area = default;
            var presentation = new LayoutParticipant((o, size, _) => [new(o, size, name)],
                (p, at) => area = new(at.X, at.Y, p.Size.Width, p.Size.Height));
            var item = CrystalListItem.BorrowSelectable(LayoutFulfillment.FixedHeight(26), () => true,
                new CrystalPresentation(presentation, c => DrawRow(c, area, name, color)));
            values.Add(item, color);
            items.Add(item);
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
        Layout = new LayoutParticipant((o, size, _) => [new(o, size, "Named colors popup")],
            (p, at) => Bounds = new(at.X, at.Y, p.Size.Width, p.Size.Height));
    }

    public void Show(Action<rgba_f> result)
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
        canvas.DrawText("Named colors · click or Space · Esc to cancel", popup.Bounds.Left, popup.Bounds.Top - 5, font, paint);
    }

    private void DrawRow(SKCanvas canvas, RectangleF r, string name, rgba_f color)
    {
        ColorParameterEditor.DrawSwatch(canvas, new(r.Left + 4, r.Top + 3, r.Left + Math.Min(42, r.Width / 3), r.Bottom - 3), color);
        using var font = new SKFont(renderer.GetTypeface(renderer.FontFamily), 13);
        using var paint = new SKPaint { Color = foreground, IsAntialias = true };
        canvas.DrawText(name, r.Left + Math.Min(50, r.Width / 3 + 8), r.Top + r.Height / 2 + 5, font, paint);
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
    }
}
