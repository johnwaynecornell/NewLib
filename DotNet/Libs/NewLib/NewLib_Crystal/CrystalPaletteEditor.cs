using CrystalCatalystLibrary.net;
using System.Drawing;
using System.Globalization;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using SkiaSharp;

namespace NewLib_Crystal;

/// <summary>Edits complete immutable definitions. The selected index and textual drafts
/// are presentation state; all colors and positions come from the parameter.</summary>
public sealed class CrystalPaletteEditor : CrystalParameterEditor
{
    private readonly Parameter<PaletteDefinition> parameter;
    private readonly CrystalParameterEditorOptions options;
    private readonly List<(CrystalText Label, CrystalButton Button)> buttons = [];
    private readonly CrystalTextEditor[] fields = new CrystalTextEditor[7];
    private readonly LayoutState layout;
    private readonly CrystalText lower, upper, colorToggle;
    private readonly CrystalButton rgbLinkButton;
    private readonly CrystalImage rgbGlyph;
    private readonly ColorEditorStyle channelStyle = new();
    private bool rgbLinked;
    private readonly CrystalSlider[] sliders = new CrystalSlider[4];
    private readonly MarkerPicker markerPicker;
    private RectangleF strip, selectionBounds, swatchBounds;

    private sealed class LayoutState
    {
        internal readonly List<(ILayoutParticipant Part, int Row, float X, float Width)> Parts = [];
        internal bool ColorExpanded = true;
        internal int Rows => ColorExpanded ? 10 : 6;
    }
    private int selected, editing = -1, invalidField = -1;
    public int SelectedIndex => selected;
    /// <summary>Presentation-only RGB equality link for the currently selected color.</summary>
    public bool RgbLinked => rgbLinked;
    public PaletteDefinition Value => parameter.Value;
    /// <summary>Presentation preference only. The swatch remains visible when collapsed.</summary>
    public bool ColorExpanded
    {
        get => layout.ColorExpanded;
        set
        {
            if (layout.ColorExpanded == value) return;
            // Explicitly withdrawing controls also withdraws their drafts and capture.
            if (!value && invalidField >= 3) Synchronize();
            layout.ColorExpanded = value;
            colorToggle.Text = value ? "RGBA ▾" : "RGBA ▸";
            Host.InvalidateLayout();
        }
    }
    /// <summary>Natural number of equal-height editor rows for a composing inspector.</summary>
    public int PreferredRows => layout.Rows;

    public CrystalPaletteEditor(Parameter<PaletteDefinition> parameter, CrystalParameterEditorOptions options,
        Action<Action<rgba_f>>? showNamedColors = null)
        : this(parameter, options, showNamedColors, new LayoutState()) { }

    private CrystalPaletteEditor(Parameter<PaletteDefinition> parameter, CrystalParameterEditorOptions options,
        Action<Action<rgba_f>>? showNamedColors, LayoutState layout)
        : base(parameter, new CrystalLayoutHost(new LayoutParticipant(
            (o,s,orientation) => [new(o,s,"Palette editor",orientation, Slots(layout,s))],
            (p,at) => { foreach(var slot in p.Children) slot.Proposition.Participant.Arrange(slot.Proposition,
                (at.X+slot.Offset.X,at.Y+slot.Offset.Y)); })))
    {
        this.parameter = parameter;
        this.options = options;
        this.layout = layout;
        markerPicker = new MarkerPicker(this);
        var stripLayout = Fill("Palette strip", r => strip = r);
        layout.Parts.Add((stripLayout, 0, 0, 1));
        Host.Bind(stripLayout, DrawStrip, markerPicker);

        // Fixed allocation: changing a selection or dragging a stop must repaint,
        // not invalidate the host's plan and withdraw pointer capture.
        var selectionLayout = Fill("Selected stop", r => selectionBounds = r);
        layout.Parts.Add((selectionLayout, 1, 0, .32f));
        Host.Bind(selectionLayout, DrawSelection);
        Button("‹", 1, .32f, .10f, () => Select(Math.Max(0, selected - 1)), edit: false);
        Button("›", 1, .42f, .10f, () => Select((selected + 1) % Value.Stops.Count), edit: false);
        Button("+", 1, .52f, .12f, Insert);
        Button("−", 1, .64f, .12f, Remove);
        Button("←", 1, .76f, .12f, () => Move(-1));
        Button("→", 1, .88f, .12f, () => Move(1));
        Button("Anchor / auto", 2, 0, .40f, ToggleAnchor);
        Field(0, 2, .40f, .60f);
        Label("Domain min", 3, 0, .23f); Field(1, 3, .23f, .27f);
        Label("max", 3, .50f, .16f); Field(2, 3, .66f, .34f);
        lower = Button("Lower", 4, 0, .5f, () => Change(v => v.WithBoundaries(Toggle(v.Lower), v.Upper)));
        upper = Button("Upper", 4, .5f, .5f, () => Change(v => v.WithBoundaries(v.Lower, Toggle(v.Upper))));

        var swatchLayout = Fill("Selected stop color", r => swatchBounds = r);
        layout.Parts.Add((swatchLayout, 5, 0, .22f));
        Host.Bind(swatchLayout, DrawSwatch);
        colorToggle = Button("RGBA ▾", 5, .22f, .22f, () => ColorExpanded = !ColorExpanded, edit: false);
        Button("Named colors ▸", 5, .44f, .39f, () => showNamedColors?.Invoke(c => ChangeColor(new(c.r, c.g, c.b, c.a))),
            showNamedColors is not null);
        rgbGlyph = new(LockGlyph(false), ownsImage: true) { PreferredScale = .7f };
        rgbLinkButton = new(image: rgbGlyph)
        {
            Style = options.ButtonStyle with { Padding = new SizeF(2, 2) },
            PermittedPresentations = ButtonPresentation.Image,
            Enabled = !parameter.IsReadOnly
        };
        rgbLinkButton.Activated += _ => ToggleRgbLink();
        Host.Bind(rgbLinkButton);
        layout.Parts.Add((rgbLinkButton.Layout, 5, .83f, .17f));
        for (int i = 0; i < sliders.Length; i++)
        {
            int channel = i, row = 6 + i;
            Label("RGBA"[i].ToString(), row, 0, .09f);
            Field(i + 3, row, .09f, .48f);
            sliders[i] = new CrystalSlider(() => SliderProjection(ChannelValue(Value.Stops[selected].Color, channel)),
                v => SetChannel(channel, v), mode: CrystalSliderMode.Open)
            {
                Style = options.SliderStyle with
                {
                    Accent = i switch { 0 => channelStyle.Red, 1 => channelStyle.Green,
                        2 => channelStyle.Blue, _ => channelStyle.Alpha }
                }
            };
            layout.Parts.Add((sliders[i].Layout, row, .57f, .43f));
            Host.Bind(sliders[i].Layout, sliders[i].OnDraw, parameter.IsReadOnly ? null : sliders[i], sliders[i]);
        }
        Initialize();
    }

    private static IEnumerable<LayoutSlot> Slots(LayoutState layout, (float Width, float Height) size)
    {
        float row = size.Height / layout.Rows;
        foreach (var p in layout.Parts)
            if (p.Row < layout.Rows && p.Width * size.Width > 2 &&
                p.Part.Suggest((p.Width * size.Width - 2, row)).FirstOrDefault() is { } plan)
                yield return new(plan, (p.X * size.Width, p.Row * row));
    }

    private static LayoutParticipant Fill(string name,Action<RectangleF> place) =>
        new((o,s,_)=>[new(o,s,name)],(p,at)=>place(new(at.X,at.Y,p.Size.Width,p.Size.Height)));

    private CrystalText Button(string text,int row,float x,float width,Action action,bool available=true,bool edit=true)
    {
        var label=new CrystalText(text,options.Renderer);
        var button=new CrystalButton(label){Style=options.ButtonStyle,Enabled=available&&(!edit||!parameter.IsReadOnly)};
        button.Activated+=_=>action(); buttons.Add((label,button)); Host.Bind(button);
        layout.Parts.Add((button.Layout,row,x,width)); return label;
    }
    private void Label(string text,int row,float x,float width)
    {
        // Labels are disabled buttons solely for their existing text layout.
        Button(text,row,x,width,()=>{},false);
    }
    private void Field(int index,int row,float x,float width)
    {
        var field=fields[index]=options.CreateTextEditor(); field.MultiLine=false;
        field.IsReadOnly=parameter.IsReadOnly;
        field.Changed+=()=>Edit(index);
        var part=Fill("Palette value",r=>field.Bounds=r);
        layout.Parts.Add((part,row,x,width)); Host.Bind(part,field.OnDraw,field,field);
    }
    private void Edit(int i)
    {
        if(Synchronizing||!Enabled||parameter.IsReadOnly) return;
        editing=i;
        try
        {
            string text=fields[i].Text.Trim();
            if(i==0&&text.Length==0) { Change(v=>Replace(v,v.Stops[selected] with {Position=null}),true); return; }
            if(!double.TryParse(text,NumberStyles.Float,CultureInfo.InvariantCulture,out double n)||!double.IsFinite(n))
            { SetError("Enter a finite number (blank position distributes)."); return; }
            Change(v=>i switch
            {
                0=>Replace(v,v.Stops[selected] with {Position=n}),
                1=>v.WithDomain(n,v.DomainMaximum),
                2=>v.WithDomain(v.DomainMinimum,n),
                _=>Replace(v,v.Stops[selected] with {Color=Channel(v.Stops[selected].Color,i-3,n)})
            },true);
        }
        finally { editing = -1; invalidField = ValidationError is null ? -1 : i; }
    }
    public void EditText(int field,string text)=>fields[field].Text=text;
    private rgba_d Channel(rgba_d c, int i, double n) => rgbLinked && i < 3
        ? new(n, n, n, c.a)
        : i switch { 0 => new(n, c.g, c.b, c.a), 1 => new(c.r, n, c.b, c.a),
            2 => new(c.r, c.g, n, c.a), _ => new(c.r, c.g, c.b, n) };

    private static bool IsGrey(rgba_d color) => color.r == color.g && color.r == color.b;
    private SKImage LockGlyph(bool linked) => CrystalLockGlyph.CreateImage(linked,
        linked ? options.SliderStyle.Accent : channelStyle.Alpha, channelStyle.GlyphBackground);

    private void SetRgbLink(bool linked)
    {
        if (rgbLinked == linked) return;
        rgbLinked = linked;
        // Both images have identical dimensions, so changing the glyph only repaints.
        rgbGlyph.Image = LockGlyph(linked);
    }

    /// <summary>Link using red as the reference; unlocking never changes the palette.
    /// Unequal committed colors (selection, presets or external updates) withdraw the link.</summary>
    public void ToggleRgbLink()
    {
        if (!Enabled || parameter.IsReadOnly) return;
        if (rgbLinked) { SetRgbLink(false); return; }
        var color = Value.Stops[selected].Color;
        int index = selected;
        if (!IsGrey(color) && !Change(v => Replace(v, v.Stops[index] with
            { Color = new(color.r, color.r, color.r, color.a) }))) return;
        if (selected == index && IsGrey(Value.Stops[selected].Color)) SetRgbLink(true);
    }
    private static double ChannelValue(rgba_d c, int i) => i switch
    { 0 => c.r, 1 => c.g, 2 => c.b, _ => c.a };

    // Project to the promoted float slider without rounding the authoritative
    // double or losing its extended-value indication even very near 0 or 1.
    private static float SliderProjection(double value) => value < 0
        ? -Math.Max(float.Epsilon, (float)Math.Min(-value, float.MaxValue))
        : value > 1 ? Math.Max(MathF.BitIncrement(1f), (float)Math.Min(value, float.MaxValue))
        : (float)value;

    public void SetChannel(int channel, double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(channel);
        if (channel >= 4) throw new ArgumentOutOfRangeException(nameof(channel));
        if (Value.Stops[selected].Color.Equals(Channel(Value.Stops[selected].Color, channel, value))) return;
        Change(v => Replace(v, v.Stops[selected] with { Color = Channel(v.Stops[selected].Color, channel, value) }));
    }

    private PaletteDefinition Replace(PaletteDefinition v,PaletteStop stop)
    {var a=v.Stops.ToArray();a[selected]=stop;return v.WithStops(a);}
    private bool Change(Func<PaletteDefinition,PaletteDefinition> proposal,bool draft=false)
    {
        if(!Enabled||parameter.IsReadOnly) return false;
        try{return TryCommit(proposal(Value),draft);}
        catch(ArgumentException e){SetError(e.Message);return false;}
    }
    public void Select(int index)
    {selected=Math.Clamp(index,0,Value.Stops.Count-1);Synchronize();}
    public void Insert()
    {
        int index=selected+1;
        // Insert before the final stop when possible, preserving explicit endpoints.
        if(index==Value.Stops.Count&&index>1) index--;
        else if(Value.Stops.Count==1&&Value.Stops[0].Position>=Value.DomainMaximum)index=0;
        if(Change(v=>{var a=v.Stops.ToList();a.Insert(index,new(null,v.Stops[selected].Color));return v.WithStops(a);}))
            Select(index);
    }
    public void Remove()
    {
        if(Value.Stops.Count<=1)return;
        int index=selected;
        if(Change(v=>{var a=v.Stops.ToList();a.RemoveAt(index);return v.WithStops(a);}))Select(index);
    }
    public void Move(int delta)
    {
        int from=selected,to=from+delta;
        if(to<0||to>=Value.Stops.Count)return;
        if(Change(v=>{var a=v.Stops.ToList();(a[from],a[to])=(a[to],a[from]);return v.WithStops(a);}))Select(to);
    }
    public void ToggleAnchor()=>Change(v=>Replace(v,v.Stops[selected] with
        {Position=v.Stops[selected].Position.HasValue?null:v.Resolved.Stops[selected].Position}));
    public void ChangeColor(rgba_d color)=>Change(v=>Replace(v,v.Stops[selected] with {Color=color}));
    private static PaletteBoundary Toggle(PaletteBoundary mode)=>mode==PaletteBoundary.Hold?PaletteBoundary.Transparent:PaletteBoundary.Hold;

    protected override void Present(object? actual,bool preserveDraft)
    {
        if(actual is not PaletteDefinition v)return;
        invalidField = -1;
        selected=Math.Clamp(selected,0,v.Stops.Count-1);
        var s=v.Stops[selected]; var c=s.Color;
        if (rgbLinked && !IsGrey(c)) SetRgbLink(false);
        double?[] values=[s.Position,v.DomainMinimum,v.DomainMaximum,c.r,c.g,c.b,c.a];
        for(int i=0;i<values.Length;i++)
            if(!preserveDraft||i!=editing)fields[i].Text=values[i]?.ToString("G",CultureInfo.InvariantCulture)??"";
        lower.Text = "Lower: " + v.Lower;
        upper.Text = "Upper: " + v.Upper;
        foreach (var slider in sliders) slider.Refresh();
        markerPicker.Refresh();
    }
    private static rgba_f DisplayProjection(rgba_d c) => new((float)Math.Clamp(c.r, 0, 1),
        (float)Math.Clamp(c.g, 0, 1), (float)Math.Clamp(c.b, 0, 1), (float)Math.Clamp(c.a, 0, 1));

    private void DrawSwatch(SKCanvas canvas)
    {
        // A transparent stop can still carry useful RGB for interpolation.
        // Show the pure chroma and the actual alpha contribution side by side.
        var rect = new SKRect(swatchBounds.Left, swatchBounds.Top, swatchBounds.Right, swatchBounds.Bottom);
        var c = DisplayProjection(Value.Stops[selected].Color);
        ColorParameterEditor.DrawSwatch(canvas, new(rect.Left, rect.Top, rect.MidX, rect.Bottom),
            new(c.r, c.g, c.b, 1), options.SliderStyle.Track);
        ColorParameterEditor.DrawSwatch(canvas, new(rect.MidX, rect.Top, rect.Right, rect.Bottom),
            c, options.SliderStyle.Track);
    }

    private void DrawSelection(SKCanvas canvas)
    {
        var r = selectionBounds;
        if (r.Width <= 0 || r.Height <= 0) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(new SKRect(r.Left, r.Top, r.Right, r.Bottom));
        var v = Value;
        string text = $"{selected + 1}/{v.Stops.Count}  {v.Resolved.Stops[selected].Position:G5}";
        using var font = new SKFont(options.Renderer.GetTypeface(options.Renderer.FontFamily), Math.Min(13, r.Height * .75f));
        using var paint = new SKPaint { IsAntialias = true, Color = options.SliderStyle.Accent };
        paint.Style = v.Stops[selected].Position.HasValue ? SKPaintStyle.Fill : SKPaintStyle.Stroke;
        canvas.DrawCircle(r.Left + 5, r.Top + r.Height / 2, 3, paint);
        paint.Style = SKPaintStyle.Fill;
        paint.Color = options.ButtonStyle.Font.Foreground ?? options.Renderer.DefaultFg;
        canvas.DrawText(text, r.Left + 12, r.Top + (r.Height + font.Size) / 2 - 2, font, paint);
    }

    // The strip includes both the distribution domain and all explicit anchors.
    // A gesture freezes this transform so endpoint motion doesn't rescale itself.
    private readonly record struct StripRange(double Minimum, double Maximum)
    {
        internal static StripRange Of(PaletteDefinition value) => new(
            Math.Min(value.DomainMinimum, value.Resolved.Minimum),
            Math.Max(value.DomainMaximum, value.Resolved.Maximum));
        internal double Fraction(double value)
        {
            double span = Maximum - Minimum;
            return Math.Clamp(double.IsFinite(span) ? (value - Minimum) / span :
                (value / 2 - Minimum / 2) / (Maximum / 2 - Minimum / 2), 0, 1);
        }
        internal double At(double fraction)
        {
            fraction = Math.Clamp(fraction, 0, 1);
            if (fraction == 0) return Minimum;
            if (fraction == 1) return Maximum;
            return Minimum * (1 - fraction) + Maximum * fraction;
        }
    }

    private float MarkerInset => Math.Min(5, strip.Width / 4);
    private float MarkerX(StripRange range, double value) =>
        MarkerInset + (strip.Width - 2 * MarkerInset) * (float)range.Fraction(value);

    private void DrawStrip(SKCanvas canvas)
    {
        if (strip.Width <= 0 || strip.Height <= 0) return;
        var v = Value.Resolved;
        var range = markerPicker.Range ?? StripRange.Of(Value);
        using var paint = new SKPaint { IsAntialias = true };
        float top = strip.Top, h = strip.Height * .65f;
        ColorParameterEditor.DrawSwatch(canvas, new(strip.Left, top, strip.Right, top + h), default);
        int n = Math.Clamp((int)strip.Width, 1, 1024);
        for (int i = 0; i < n; i++)
        {
            double fraction = ((i + .5) * strip.Width / n - MarkerInset) / (strip.Width - 2 * MarkerInset);
            paint.Color = ColorParameterEditor.DisplayColor(DisplayProjection(v.Evaluate(range.At(fraction))));
            canvas.DrawRect(SKRect.Create(strip.Left + i * strip.Width / n, top, strip.Width / n + .1f, h), paint);
        }
        float markerY = top + h + (strip.Height - h) / 2;
        for (int i = 0; i < v.Stops.Count; i++)
        {
            paint.Color = i == selected ? options.SliderStyle.Accent : options.Renderer.DefaultFg;
            paint.Style = Value.Stops[i].Position.HasValue ? SKPaintStyle.Fill : SKPaintStyle.Stroke;
            canvas.DrawCircle(strip.Left + MarkerX(range, v.Stops[i].Position), markerY,
                i == selected ? 4 : 3, paint);
        }
    }

    private sealed class MarkerPicker(CrystalPaletteEditor owner) : ICrystalInteractionTarget, ICrystalInvalidation
    {
        private PaletteDefinition? expected;
        private float offset, lastX;
        private bool writing;
        private int index = -1;
        public StripRange? Range { get; private set; }
        public RectangleF Bounds { get => owner.strip; set => owner.strip = value; }
        public event Action? LayoutChanged { add { } remove { } }
        public event Action? RedrawRequested;
        public void Refresh()
        {
            if (!writing && expected is not null && !ReferenceEquals(expected, owner.Value))
            {
                Range = null;
                expected = null;
                index = -1;
            }
            RedrawRequested?.Invoke();
        }

        public void PointerDown(PointF position, CrystalMouseButton button)
        {
            if (button != CrystalMouseButton.Left || Bounds.Width <= 0) return;
            CancelPointerCapture();
            var value = owner.Value;
            var range = StripRange.Of(value);
            int nearest = Enumerable.Range(0, value.Stops.Count).MinBy(i =>
                Math.Abs(owner.MarkerX(range, value.Resolved.Stops[i].Position) - position.X));
            float marker = owner.MarkerX(range, value.Resolved.Stops[nearest].Position);
            owner.Select(nearest);
            // All strip clicks select; only a grab close to a filled marker
            // begins a drag. A distributed stop remains distributed.
            if (!ReferenceEquals(value, owner.Value) || !owner.Enabled || owner.parameter.IsReadOnly || !value.Stops[nearest].Position.HasValue ||
                Math.Abs(marker - position.X) > 8 || position.Y < Bounds.Height * .55f) return;
            Range = range;
            expected = value;
            index = nearest;
            offset = marker - position.X;
            lastX = position.X;
        }

        public void PointerMove(PointF position)
        {
            if (Range is not { } range || expected is null) return;
            if (!ReferenceEquals(expected, owner.Value) || owner.selected != index || !owner.Enabled)
            { CancelPointerCapture(); return; }
            float length = Bounds.Width - 2 * owner.MarkerInset;
            if (length <= 0 || !float.IsFinite(position.X) || position.X == lastX) return;
            lastX = position.X;
            double candidate = range.At((position.X + offset - owner.MarkerInset) / length);
            if (expected.Stops[index].Position == candidate) return;
            // Resolve the full immutable proposal; invalid crossings (including
            // collapsed distributed intervals) leave the last legal value intact.
            PaletteDefinition proposal;
            try { proposal = owner.Replace(expected, expected.Stops[index] with { Position = candidate }); }
            catch (ArgumentException) { return; }
            if (owner.Check(proposal) is not null) return;
            writing = true;
            try
            {
                if (owner.TryCommit(proposal) && expected is not null && index >= 0)
                {
                    var actual = owner.Value;
                    if (actual.Stops.Count != expected.Stops.Count || owner.selected != index || !actual.Stops[index].Position.HasValue)
                        CancelPointerCapture();
                    else expected = actual;
                }
            }
            finally { writing = false; }
        }

        public void PointerUp(PointF position, CrystalMouseButton button)
        {
            if (button != CrystalMouseButton.Left) return;
            PointerMove(position);
            CancelPointerCapture();
        }
        public void CancelPointerCapture()
        {
            Range = null;
            expected = null;
            index = -1;
            Refresh();
        }
        public void SetFocus(bool focused) { if (!focused) CancelPointerCapture(); }
        public void OnIdle(double timeSeconds) { }
        public void KeyDown(KeyCode key, bool shift, bool control) { }
        public void TextInput(string text) { }
    }

    protected override void DisposePresentation()
    {
        foreach(var f in fields)f.Dispose();
        foreach (var slider in sliders) slider.Dispose();
        foreach(var (label,button) in buttons){button.Dispose();label.Dispose();}
        rgbLinkButton.Dispose();
        rgbGlyph.Dispose();
    }
}
