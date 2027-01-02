using System.Drawing;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.FileSystems;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Application-owned modal presentation; the selected path is passed to the
/// existing operation only after dismissal. The picker itself never writes.</summary>
internal sealed class FilePickerOverlay : ICrystalSkia, ICrystalInteractionTarget, ICrystalContextTarget, ICrystalInvalidation, ICrystalCursor, IDisposable
{
    private readonly AnsiSkiaRenderer renderer;
    private readonly CrystalPanelServices services;
    private readonly CrystalPopupHost popup = new() { BackdropColor = Color.FromArgb(180, 0, 0, 0), BorderColor = Color.Cyan };
    private CrystalFilePicker? picker;
    private RectangleF bounds;
    internal FilePickerOverlay(AnsiSkiaRenderer renderer, CrystalPanelServices services)
    {
        this.renderer = renderer; this.services = services;
        Layout = new LayoutParticipant((o,s,_) => [new(o,s,"File picker overlay")],
            (p,at) => Bounds = new(at.X,at.Y,p.Size.Width,p.Size.Height));
        popup.Closed += _ =>
        {
            var old = picker; picker = null;
            if (old is not null) { old.LayoutChanged -= Changed; old.RedrawRequested -= Redraw; old.CursorChanged -= CursorUpdated; old.Dispose(); }
            Changed(); CursorUpdated();
        };
    }
    internal bool Visible => popup.IsVisible;
    internal CrystalFilePicker? Picker => picker;
    internal bool TextFocused => picker?.FocusedLeaf is CrystalTextEditor;
    public bool AcceptsInput => Visible;
    public ILayoutParticipant Layout { get; }
    public event Action? LayoutChanged;
    public event Action? RedrawRequested;
    private void Changed() { LayoutChanged?.Invoke(); Redraw(); }
    private void Redraw() => RedrawRequested?.Invoke();
    public event Action? CursorChanged;
    private void CursorUpdated() => CursorChanged?.Invoke();
    public ICrystalCursor? ResolveCursor() => Visible ? picker?.ResolveCursor() : null;
    public CrystalCursorKind CursorKind => ResolveCursor()?.CursorKind ?? CrystalCursorKind.None;
    public CrystalCursor GetStandardCursor() => ResolveCursor()?.GetStandardCursor() ?? throw new NotSupportedException();
    public (PixData pix, int hot_x, int hot_y) GetCustomCursor() => ResolveCursor()?.GetCustomCursor() ?? throw new NotSupportedException();
    internal void Show(FileSelectionOptions options, string initialPath, Action<string> accept)
        => ShowCore(options, initialPath, path => accept(path[0]));

    internal void ShowMany(FileSelectionOptions options, string initialPath, Action<IReadOnlyList<string>> accept)
        => ShowCore(options, initialPath, accept);

    private void ShowCore(FileSelectionOptions options, string initialPath, Action<IReadOnlyList<string>> accept)
    {
        Cancel();
        string directory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), filename = "";
        // Path interpretation is lexical here; discovery, including a missing parent, remains asynchronous.
        try
        {
            if (!string.IsNullOrEmpty(initialPath))
            {
                string full = Path.GetFullPath(initialPath);
                if (Path.EndsInDirectorySeparator(initialPath) || Path.GetPathRoot(full) == full)
                    directory = full;
                else { directory = Path.GetDirectoryName(full) ?? directory; filename = Path.GetFileName(full); }
            }
        }
        catch (Exception error) when (error is ArgumentException or IOException or NotSupportedException) { }
        var next = new CrystalFilePicker(renderer, directory, options, copyText: services.WriteClipboard, readText: services.ReadClipboard);
        picker = next;
        if (options.AllowMultiple)
            next.SelectionsAccepted += paths => { popup.Accept(); accept(paths); };
        else next.SelectionAccepted += path => { popup.Accept(path); accept([path]); };
        next.Cancelled += Cancel;
        next.LayoutChanged += Changed;
        next.RedrawRequested += Redraw;
        next.CursorChanged += CursorUpdated;
        next.Bounds = new(0, 0, 720, 450);
        next.Filename = options.AllowMultiple ? "" : filename;
        popup.Show(next, WindowBounds);
        Fit(); next.FocusFilename(); Changed();
    }
    private RectangleF WindowBounds => bounds.Width > 0 && bounds.Height > 0 ? bounds : new(0,0,800,600);
    private void Fit()
    {
        if (!Visible) return;
        var area = WindowBounds;
        float w = area.Width * .92f, h = area.Height * .88f;
        popup.SetLayout(area, new(area.Left+(area.Width-w)/2,area.Top+(area.Height-h)/2,w,h));
    }
    public RectangleF Bounds { get => bounds; set { bounds = value; Fit(); } }
    internal void Cancel() => popup.Cancel();
    public void OnDraw(SKCanvas canvas) { if (Visible) popup.OnDraw(canvas); }
    private PointF Absolute(PointF p) => new(p.X+bounds.X,p.Y+bounds.Y);
    public void PointerDown(PointF p, CrystalMouseButton button) => popup.PointerDown(Absolute(p),button);
    public void PointerDown(PointF p, CrystalMouseButton button, bool shift, bool control) =>
        popup.PointerDown(Absolute(p),button,shift,control);
    public void PointerMove(PointF p) => popup.PointerMove(Absolute(p));
    public void PointerUp(PointF p, CrystalMouseButton button) => popup.PointerUp(Absolute(p),button);
    public void SetFocus(bool focus) => popup.SetFocus(focus);
    public void CancelPointerCapture() => ((ICrystalInteractionTarget)popup).CancelPointerCapture();
    public void OnIdle(double time) => popup.OnIdle(time);
    public void KeyDown(KeyCode key, bool shift, bool control)
    {
        if (key == KeyCode.Tab && !control) { picker?.MoveFocus(shift); return; }
        popup.KeyDown(key,shift,control);
    }
    public void TextInput(string text) => popup.TextInput(text);
    public CrystalContextRequest? GetContextRequest(PointF? position) => ResolveContext(position,null).Request;
    public CrystalContextResolution ResolveContext(PointF? position, CrystalContextFallback? fallback)
    {
        if (!Visible) return default;
        PointF? local = position is { } p ? new(p.X+bounds.X-popup.Bounds.X,p.Y+bounds.Y-popup.Bounds.Y) : null;
        var result = popup.ResolveContext(local,fallback);
        return result.Request is { } request ? new(request with
        { Anchor = new(request.Anchor.X+popup.Bounds.X-bounds.X,request.Anchor.Y+popup.Bounds.Y-bounds.Y) }) : result;
    }
    public void Dispose() => Cancel();
}
