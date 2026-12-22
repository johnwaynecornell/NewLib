using System.Drawing;
using System.Globalization;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using SkiaSharp;

namespace NewLib_Crystal;

/// <summary>Composite RGBA presentation. Text accepts all finite floats; slider gestures
/// write in [0,1]. Slider display clamps only, with grey track for extended values.</summary>
public sealed class ColorParameterEditor : ICrystalParameterEditor
{
    private readonly ColorChannels channels;
    private readonly CrystalTextEditor[] fields = new CrystalTextEditor[4];
    private readonly CrystalSlider[] sliders = new CrystalSlider[4];
    private readonly string?[] errors = new string?[4];
    private readonly LayoutParticipant[] fieldLayouts = new LayoutParticipant[4], labels = new LayoutParticipant[4];
    private readonly RectangleF[] labelBounds = new RectangleF[4];
    private readonly CrystalImage glyph;
    private readonly ColorEditorStyle style;
    private readonly CrystalButton link, named;
    private readonly CrystalText namedLabel, rgbLabel;
    private readonly AnsiSkiaRenderer renderer;
    private readonly LayoutParticipant swatch;
    private RectangleF swatchBounds;
    private bool disposed;
    private string? reportedError;
    public IParameter Parameter { get; }
    public bool Enabled { get => Host.Enabled; set => Host.Enabled = value; }
    public string? ValidationError => Error;
    public event Action? ValidationChanged;
    private void Notify()
    {
        if (reportedError == Error) return;
        reportedError = Error;
        ValidationChanged?.Invoke();
    }
    public void RevertDraft() => Synchronize();
    private int editing = -1;
    private bool syncing, displayedLink, ready;
    public CrystalLayoutHost Host { get; }
    public ColorChannels Channels => channels;
    /// <summary>Presentation only; changing it does not clamp the parameter.</summary>
    public CrystalSliderMode SliderMode
    {
        get => sliders[0].Mode;
        set
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (!Enum.IsDefined(value)) throw new ArgumentOutOfRangeException(nameof(value));
            foreach (var slider in sliders) slider.Mode = value;
        }
    }
    public string? Error => errors.FirstOrDefault(e => e is not null) ?? Parameter.Validate(Parameter.UntypedValue);
    public string Text(int channel) => fields[channel].Text;

    public ColorParameterEditor(Parameter<rgba_f> parameter, AnsiSkiaRenderer renderer,
        Func<CrystalTextEditor> createEditor, Action<Action<rgba_f>>? showPalette = null, ColorEditorStyle? style = null)
    {
        Parameter = parameter;
        this.style = style ?? new();
        glyph = new(LockGlyph(false), ownsImage: true);
        this.renderer = renderer;
        channels = new(parameter);
        Host = new(new LayoutParticipant(Suggest, Arrange));
        for (int i = 0; i < 4; i++)
        {
            int index = i;
            fields[i] = createEditor();
            fields[i].IsReadOnly = parameter.IsReadOnly;
            fields[i].Padding = new SizeF(4, 1);
            fields[i].Changed += () => TextChanged(index);
            fieldLayouts[i] = Fill("Color channel", r => fields[index].Bounds = r);
            Host.Bind(fieldLayouts[i], fields[i].OnDraw, fields[i], fields[i]);
            labels[i] = Fill("Channel name", r => labelBounds[index] = r);
            Host.Bind(labels[i], c => DrawLabel(c, index));
            sliders[i] = new CrystalSlider(() => channels.Get(index), v => SetChannel(index, v), mode: this.style.SliderMode)
            { Style = new() { Accent = ChannelColor(index), Track = this.style.Border, Extended = this.style.Extended, Focus = this.style.Accent } };
            Host.Bind(sliders[i].Layout, sliders[i].OnDraw, parameter.IsReadOnly ? null : sliders[i], sliders[i]);
        }
        swatch = Fill("Color swatch", r => swatchBounds = r);
        Host.Bind(swatch, c => DrawSwatch(c, ToRect(swatchBounds), channels.Value, this.style.Border));
        rgbLabel = new("RGB", renderer);
        link = new CrystalButton(rgbLabel, glyph) { Style = (this.style.LinkButton ?? this.style.Button) with { Padding = new SizeF(2, 2) } };
        link.Activated += _ => ToggleLink();
        Host.Bind(link);
        namedLabel = new("Named colors ▸", renderer);
        named = new CrystalButton(namedLabel) { Style = this.style.Button };
        named.Enabled = showPalette is not null && !parameter.IsReadOnly;
        link.Enabled = !parameter.IsReadOnly;
        named.Activated += _ => showPalette?.Invoke(SetColor);
        Host.Bind(named);
        channels.Changed += Synchronize;
        Synchronize();
        ready = true;
    }

    public void EditText(int channel, string text) => fields[channel].Text = text;
    public void ToggleLink()
    {
        if (disposed || !Enabled || Parameter.IsReadOnly) return;
        try { channels.SetLinked(!channels.Linked); Synchronize(); }
        catch (Exception ex) { errors[0] = ex.Message; Notify(); }
    }
    public void SetColor(rgba_f color)
    {
        if (disposed || !Enabled || Parameter.IsReadOnly) return;
        try { channels.SetColor(color); Synchronize(); }
        catch (Exception ex) { errors[0] = ex.Message; Notify(); }
    }
    public bool TextInput(string text)
    {
        var field = fields.FirstOrDefault(f => f.IsFocused);
        if (field is null || !Enabled || Parameter.IsReadOnly || disposed) return false;
        field.TextInput(text);
        return true;
    }

    private void TextChanged(int channel)
    {
        if (syncing || disposed || !Enabled || Parameter.IsReadOnly) return;
        if (!float.TryParse(fields[channel].Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) || !float.IsFinite(v))
        {
            errors[channel] = "Enter a finite RGBA channel value.";
            Notify();
            return;
        }
        editing = channel;
        try { SetChannel(channel, v); }
        finally { editing = -1; }
    }

    public void SetChannel(int channel, float value)
    {
        if ((uint)channel >= 4) throw new ArgumentOutOfRangeException(nameof(channel));
        if (disposed || !Enabled || Parameter.IsReadOnly) return;
        try
        {
            errors[channel] = null;
            channels.Set(channel, value);
            Synchronize();
        }
        catch (Exception error) { errors[channel] = error.Message; Notify(); }
    }

    public void Synchronize()
    {
        syncing = true;
        try
        {
            for (int i = 0; i < 4; i++)
            {
                if (i != editing || !float.TryParse(fields[i].Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var draft) || draft != channels.Get(i))
                {
                    fields[i].Text = channels.Get(i).ToString("G", CultureInfo.InvariantCulture);
                    errors[i] = null;
                }
                sliders[i].Refresh();
            }
            if (displayedLink != channels.Linked)
            {
                displayedLink = channels.Linked;
                glyph.Image = LockGlyph(displayedLink);
            }
        }
        finally { syncing = false; }
        if (ready) Notify();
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
    private SKColor ChannelColor(int i) => i switch
    {
        0 => style.Red, 1 => style.Green, 2 => style.Blue, _ => style.Alpha
    };

    private void DrawLabel(SKCanvas canvas, int i)
    {
        var r = ToRect(labelBounds[i]);
        if (r.Width <= 0 || r.Height <= 0) return;
        using var font = new SKFont(renderer.GetTypeface(renderer.FontFamily), Math.Min(14, r.Height * .8f));
        using var paint = new SKPaint { Color = ChannelColor(i), IsAntialias = true };
        canvas.DrawText("RGBA"[i].ToString(), r.Left + 2, r.MidY + font.Size * .35f, font, paint);
    }

    public static SKColor DisplayColor(rgba_f c) => new(Byte(c.r), Byte(c.g), Byte(c.b), Byte(c.a));
    private static byte Byte(float v) => (byte)Math.Round(Math.Clamp(float.IsFinite(v) ? v : 0, 0, 1) * 255);
    public static void DrawSwatch(SKCanvas canvas, SKRect rect, rgba_f color, SKColor? border = null)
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
        paint.Style = SKPaintStyle.Stroke; paint.Color = border ?? new SKColor(53, 65, 78);
        canvas.DrawRect(rect, paint);
    }

    private SKImage LockGlyph(bool linked) => CrystalLockGlyph.CreateImage(linked,
        linked ? style.Accent : style.Alpha, style.GlyphBackground);

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        channels.Changed -= Synchronize;
        channels.Dispose();
        Host.Dispose();
        foreach (var f in fields) f.Dispose();
        foreach (var slider in sliders) slider.Dispose();
        link.Dispose(); glyph.Dispose(); rgbLabel.Dispose(); named.Dispose(); namedLabel.Dispose();
        ValidationChanged = null;
    }
}

/// <summary>Color presentation choices; no semantic metadata or application dependencies.</summary>
public sealed record ColorEditorStyle
{
    public CrystalSliderMode SliderMode { get; init; } = CrystalSliderMode.Open;
    public SKColor Red { get; init; } = new(255, 105, 120);
    public SKColor Green { get; init; } = new(88, 246, 173);
    public SKColor Blue { get; init; } = new(115, 158, 255);
    public SKColor Accent { get; init; } = new(88, 246, 221);
    public SKColor Alpha { get; init; } = new(180, 140, 255);
    public SKColor Border { get; init; } = new(53, 65, 78);
    public SKColor Extended { get; init; } = new(155, 168, 183);
    public SKColor GlyphBackground { get; init; } = SKColors.Transparent;
    public CrystalButtonStyle Button { get; init; } = CrystalButtonStyle.Default;
    public CrystalButtonStyle? LinkButton { get; init; }
}
