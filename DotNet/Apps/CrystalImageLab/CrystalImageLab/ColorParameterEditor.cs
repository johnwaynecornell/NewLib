using System.Drawing;
using System.Globalization;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Application-local composite presentation. Text accepts all finite floats; slider gestures
/// write in [0,1]. Slider display clamps only, with grey track for extended values.</summary>
internal sealed class ColorParameterEditor : IDisposable
{
    private readonly ColorChannels channels;
    private readonly CrystalTextEditor[] fields = new CrystalTextEditor[4];
    private readonly ChannelSlider[] sliders = new ChannelSlider[4];
    private readonly string?[] errors = new string?[4];
    private readonly LayoutParticipant[] fieldLayouts = new LayoutParticipant[4], labels = new LayoutParticipant[4];
    private readonly RectangleF[] labelBounds = new RectangleF[4];
    private readonly CrystalImage glyph = new(IonLockGlyph.Create(false), ownsImage: true);
    private readonly CrystalButton link, named;
    private readonly CrystalText namedLabel, rgbLabel;
    private readonly AnsiSkiaRenderer renderer;
    private readonly LayoutParticipant swatch;
    private RectangleF swatchBounds;
    private readonly Action changed;
    private int editing = -1;
    private bool syncing, displayedLink, ready;
    internal CrystalLayoutHost Host { get; }
    internal ColorChannels Channels => channels;
    internal string? Error => errors.FirstOrDefault(e => e is not null);
    internal string Text(int channel) => fields[channel].Text;

    internal ColorParameterEditor(Parameter<rgba_f> parameter, AnsiSkiaRenderer renderer,
        Func<CrystalTextEditor> createEditor, Action changed, Action<Action<rgba_f>> showPalette)
    {
        this.changed = changed;
        this.renderer = renderer;
        channels = new(parameter);
        Host = new(new LayoutParticipant(Suggest, Arrange));
        for (int i = 0; i < 4; i++)
        {
            int index = i;
            fields[i] = createEditor();
            fields[i].Padding = new SizeF(4, 1);
            fields[i].Changed += () => TextChanged(index);
            fieldLayouts[i] = Fill("Color channel", r => fields[index].Bounds = r);
            Host.Bind(fieldLayouts[i], fields[i].OnDraw, fields[i], fields[i]);
            labels[i] = Fill("Channel name", r => labelBounds[index] = r);
            Host.Bind(labels[i], c => DrawLabel(c, index));
            sliders[i] = new ChannelSlider(() => channels.Get(index), v => SetChannel(index, v), ChannelColor(index));
            Host.Bind(sliders[i].Layout, sliders[i].OnDraw, sliders[i], sliders[i]);
        }
        swatch = Fill("Color swatch", r => swatchBounds = r);
        Host.Bind(swatch, c => DrawSwatch(c, ToRect(swatchBounds), channels.Value));
        rgbLabel = new("RGB", renderer);
        link = new CrystalButton(rgbLabel, glyph) { Style = Ion.Button with { Padding = new SizeF(2, 2) } };
        link.Activated += _ => ToggleLink();
        Host.Bind(link);
        namedLabel = new("Named colors ▸", renderer);
        named = new CrystalButton(namedLabel) { Style = Ion.TabButton };
        named.Activated += _ => showPalette(SetColor);
        Host.Bind(named);
        channels.Changed += Synchronize;
        Synchronize();
        ready = true;
    }

    internal void EditText(int channel, string text) => fields[channel].Text = text;
    internal void ToggleLink() { channels.SetLinked(!channels.Linked); Synchronize(); }
    internal void SetColor(rgba_f color) { channels.SetColor(color); Synchronize(); }
    internal bool TextInput(string text)
    {
        var field = fields.FirstOrDefault(f => f.IsFocused);
        if (field is null) return false;
        field.TextInput(text);
        return true;
    }

    private void TextChanged(int channel)
    {
        if (syncing) return;
        if (!float.TryParse(fields[channel].Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) || !float.IsFinite(v))
        {
            errors[channel] = "Enter a finite RGBA channel value.";
            changed();
            return;
        }
        editing = channel;
        try { SetChannel(channel, v); }
        finally { editing = -1; }
    }

    internal void SetChannel(int channel, float value)
    {
        try
        {
            errors[channel] = null;
            channels.Set(channel, value);
            Synchronize();
        }
        catch (ArgumentException error) { errors[channel] = error.Message; changed(); }
    }

    internal void Synchronize()
    {
        syncing = true;
        try
        {
            for (int i = 0; i < 4; i++)
            {
                if (i != editing)
                {
                    fields[i].Text = channels.Get(i).ToString("G", CultureInfo.InvariantCulture);
                    errors[i] = null;
                }
                sliders[i].Refresh();
            }
            if (displayedLink != channels.Linked)
            {
                displayedLink = channels.Linked;
                glyph.Image = IonLockGlyph.Create(displayedLink);
            }
        }
        finally { syncing = false; }
        if (ready) changed();
    }

    private IEnumerable<LayoutProposition> Suggest(LayoutParticipant owner, (float Width, float Height) size, LayoutOrientation orientation)
    {
        var slots = new List<LayoutSlot>();
        float w = size.Width, row = size.Height / 5;
        Add(swatch, 2, 0, w * .27f - 4, row - 2);
        Add(named.Layout, w * .27f, 0, w * .73f - Math.Min(100, w / 3), row);
        Add(link.Layout, w - Math.Min(100, w / 3), 0, Math.Min(100, w / 3), row);
        for (int i = 0; i < 4; i++)
        {
            float y = (i + 1) * row;
            Add(labels[i], 2, y, 22, row);
            float fieldWidth = Math.Max(0, (w - 28) * .42f);
            Add(fieldLayouts[i], 25, y, fieldWidth, row);
            Add(sliders[i].Layout, 29 + fieldWidth, y, w - 32 - fieldWidth, row);
        }
        yield return new(owner, size, "RGBA composite", orientation, slots);
        void Add(ILayoutParticipant p, float x, float y, float width, float height)
        {
            if (width > 0 && height > 0 && p.Suggest((width, height)).FirstOrDefault() is { } plan)
                slots.Add(new(plan, (x, y)));
        }
    }

    private static void Arrange(LayoutProposition plan, (float X, float Y) at)
    {
        foreach (var s in plan.Children) s.Proposition.Participant.Arrange(s.Proposition, (at.X + s.Offset.X, at.Y + s.Offset.Y));
    }

    private static LayoutParticipant Fill(string name, Action<RectangleF> place) =>
        new((o, s, _) => [new(o, s, name)], (p, at) => place(new(at.X, at.Y, p.Size.Width, p.Size.Height)));
    private static SKRect ToRect(RectangleF r) => new(r.Left, r.Top, r.Right, r.Bottom);
    private static SKColor ChannelColor(int i) => i switch
    {
        0 => new(255, 105, 120), 1 => new(88, 246, 173), 2 => new(115, 158, 255), _ => Ion.Violet
    };

    private void DrawLabel(SKCanvas canvas, int i)
    {
        var r = ToRect(labelBounds[i]);
        if (r.Width <= 0 || r.Height <= 0) return;
        using var font = new SKFont(renderer.GetTypeface(Ion.Family), Math.Min(14, r.Height * .8f));
        using var paint = new SKPaint { Color = ChannelColor(i), IsAntialias = true };
        canvas.DrawText("RGBA"[i].ToString(), r.Left + 2, r.MidY + font.Size * .35f, font, paint);
    }

    internal static SKColor DisplayColor(rgba_f c) => new(Byte(c.r), Byte(c.g), Byte(c.b), Byte(c.a));
    private static byte Byte(float v) => (byte)Math.Round(Math.Clamp(float.IsFinite(v) ? v : 0, 0, 1) * 255);
    internal static void DrawSwatch(SKCanvas canvas, SKRect rect, rgba_f color)
    {
        if (rect.Width <= 0 || rect.Height <= 0) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(rect);
        using var paint = new SKPaint();
        for (int y = 0; y * 7 < rect.Height; y++)
        for (int x = 0; x * 7 < rect.Width; x++)
        {
            paint.Color = ((x + y) & 1) == 0 ? new SKColor(117, 123, 133) : new SKColor(65, 70, 79);
            canvas.DrawRect(SKRect.Create(rect.Left + x * 7, rect.Top + y * 7, 7, 7), paint);
        }
        paint.Color = DisplayColor(color);
        canvas.DrawRect(rect, paint);
        paint.Style = SKPaintStyle.Stroke; paint.Color = Ion.Border;
        canvas.DrawRect(rect, paint);
    }

    public void Dispose()
    {
        channels.Changed -= Synchronize;
        channels.Dispose();
        Host.Dispose();
        foreach (var f in fields) f.Dispose();
        link.Dispose(); glyph.Dispose(); rgbLabel.Dispose(); named.Dispose(); namedLabel.Dispose();
    }
}

internal sealed class ChannelSlider : ICrystalSkia, ICrystalInteractionTarget, ICrystalInvalidation
{
    private readonly Func<float> get;
    private readonly Action<float> set;
    private readonly SKColor color;
    private bool dragging, focused;
    public RectangleF Bounds { get; set; }
    public ILayoutParticipant Layout { get; }
    public event Action? RedrawRequested;
    public event Action? LayoutChanged { add { } remove { } }

    internal ChannelSlider(Func<float> get, Action<float> set, SKColor color)
    {
        this.get = get; this.set = set; this.color = color;
        Layout = new LayoutParticipant((o, s, _) => [new(o, s, "Channel slider")],
            (p, at) => Bounds = new(at.X, at.Y, p.Size.Width, p.Size.Height));
    }
    internal float DisplayValue => Math.Clamp(get(), 0, 1);
    internal bool Extended => get() < 0 || get() > 1;
    internal void Refresh() => RedrawRequested?.Invoke();
    public void OnDraw(SKCanvas canvas)
    {
        if (Bounds.Width < 4 || Bounds.Height < 4) return;
        float inset = Math.Min(6, Bounds.Width / 4), x = Bounds.Left + inset, w = Bounds.Width - 2 * inset;
        float y = Bounds.Top + Bounds.Height / 2, knob = Math.Min(5, Bounds.Height / 3);
        using var paint = new SKPaint { IsAntialias = true, Color = Ion.Border, StrokeWidth = 4, StrokeCap = SKStrokeCap.Round };
        canvas.DrawLine(x, y, x + w, y, paint);
        paint.Color = Extended ? Ion.Secondary : color;
        canvas.DrawLine(x, y, x + w * DisplayValue, y, paint);
        canvas.DrawCircle(x + w * DisplayValue, y, knob, paint);
        if (focused) { paint.Style = SKPaintStyle.Stroke; paint.StrokeWidth = 1; paint.Color = Ion.Cyan; canvas.DrawRect(new SKRect(Bounds.Left, Bounds.Top, Bounds.Right, Bounds.Bottom), paint); }
    }
    private void Move(float x)
    {
        float inset = Math.Min(6, Bounds.Width / 4);
        if (Bounds.Width > 2 * inset) set(Math.Clamp((x - inset) / (Bounds.Width - 2 * inset), 0, 1));
    }
    public void PointerDown(PointF p, CrystalMouseButton button) { if (button == CrystalMouseButton.Left) { dragging = true; Move(p.X); } }
    public void PointerMove(PointF p) { if (dragging) Move(p.X); }
    public void PointerUp(PointF p, CrystalMouseButton button) { if (dragging && button == CrystalMouseButton.Left) { dragging = false; Move(p.X); } }
    public void CancelPointerCapture() => dragging = false;
    public void SetFocus(bool value) { focused = value; Refresh(); }
    public void KeyDown(KeyCode key, bool shift, bool control)
    {
        if (key == KeyCode.Left || key == KeyCode.Right) set(Math.Clamp(DisplayValue + (key == KeyCode.Left ? -.01f : .01f), 0, 1));
        else if (key == KeyCode.Home) set(0);
        else if (key == KeyCode.End) set(1);
    }
    public void TextInput(string text) { }
    public void OnIdle(double timeSeconds) { }
}
