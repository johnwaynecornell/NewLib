using System.Drawing;
using System.Globalization;
using CrystalCatalystLibrary.net;
using CrystalImageLab.Operations;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using SkiaSharp;
using NewLib;

namespace CrystalImageLab;

/// <summary>Pilot editor policy; semantic metadata remains independent of Crystal.</summary>
internal enum ParameterEditorKind { Text, Numeric, Choice, IntegerStepper, ActiveDocument, Color }

internal sealed class OperationInspector : IDisposable
{
    private readonly AnsiSkiaRenderer renderer;
    private readonly Action redraw;
    private readonly ImageOperation[] operations = ImageOperations.Create();
    private readonly List<(CrystalText Text, CrystalButton Button)> buttons = [];
    private readonly Dictionary<ImageOperation, ParameterEditor[]> editors = [];
    private readonly CrystalButton[] selectors;
    private readonly List<(LinkedParameterPair Pair, CrystalImage Glyph, CrystalButton Button)> links = [];
    private ICrystalOperationPreview? preview;
    private readonly ResizeOperation resize;
    private readonly AspectParameterPair aspect;
    private readonly CrystalImage aspectGlyph;
    private readonly CrystalButton aspectButton;
    private readonly CrystalButton[] percentages;
    private readonly Action<Action<rgba_f>> showPalette;
    private readonly Action closePalette;
    internal ResizePreview? CurrentResizePreview => preview as ResizePreview;
    internal AspectParameterPair Aspect => aspect;
    internal ColorParameterEditor ColorEditor => editors[resize].Single(e => e.Kind == ParameterEditorKind.Color).Color!;
    internal bool IsResize => ReferenceEquals(Selected, resize);
    private string? linkError;
    internal CrossWavePreview? CurrentPreview => preview as CrossWavePreview;
    internal bool HasPreview => preview is not null;
    internal bool IsLinked(string id) => LinkFor(editors[Selected].Single(e => e.Parameter.Id == id).Parameter)?.Pair.IsLinked == true;
    internal void ToggleLink(string id) => ToggleLink(LinkFor(editors[Selected].Single(e => e.Parameter.Id == id).Parameter)!.Value.Pair);
    internal int VisibleParameterCount => VisibleEditors().Count();
    private readonly CrystalButton reset, apply;
    private readonly LayoutParticipant details;
    private RectangleF detailBounds;
    private ImageDocument? activeDocument;
    private bool blocked;
    internal ImageOperation Selected { get; private set; }
    internal IReadOnlyList<ImageOperation> Operations => operations;
    internal CrystalLayoutHost Host { get; }
    internal string? ValidationError => VisibleEditors().Select(e => e.Error).FirstOrDefault(e => e is not null)
        ?? (Selected is InterpolateOperation interpolate ? interpolate.CheckSource(activeDocument) : IsResize ? resize.SizeError : null);
    internal string? EditorText(string id) => editors[Selected].Single(e => e.Parameter.Id == id).Field?.Text;
    internal ParameterEditorKind EditorKind(string id) => editors[Selected].Single(e => e.Parameter.Id == id).Kind;
    internal void Step(string id, int delta) => editors[Selected].Single(e => e.Parameter.Id == id).Step(delta);
    internal void CaptureActive(string id) => editors[Selected].Single(e => e.Parameter.Id == id).CaptureActive();

    internal OperationInspector(AnsiSkiaRenderer renderer, Func<CrystalTextEditor> createEditor, Action applyOperation, Action redraw,
        Func<ImageOperation, IParameter, ParameterEditorKind?>? presentationOverride = null, Action<Action<rgba_f>>? showPalette = null, Action? closePalette = null)
    {
        this.renderer = renderer;
        this.redraw = redraw;
        this.showPalette = showPalette ?? (_ => { });
        this.closePalette = closePalette ?? (() => { });
        resize = operations.OfType<ResizeOperation>().Single();
        aspect = new(resize);
        Selected = operations[0];
        Host = new(new LayoutParticipant(Suggest, Arrange)) { Background = Ion.Graphite };
        selectors = operations.Select(op => Button(op.Name, () => Select(op))).ToArray();
        details = Fill("Operation description", bounds => detailBounds = bounds);
        Host.Bind(details, DrawDetails);
        var cross = operations.OfType<CrossWaveOperation>().Single();
        AddLink("Amplitude", cross.AmplitudeX, cross.AmplitudeY);
        AddLink("Period", cross.PeriodX, cross.PeriodY);
        foreach (var operation in operations)
            editors.Add(operation, operation.Parameters.Select(p => new ParameterEditor(this, p, createEditor,
                presentationOverride?.Invoke(operation, p) ?? DefaultKind(p))).ToArray());
        aspectGlyph = new CrystalImage(IonLockGlyph.Create(true), ownsImage: true);
        aspectButton = new CrystalButton(image: aspectGlyph) { Style = Ion.Button with { Padding = new SizeF(2, 2) } };
        aspectButton.Activated += _ => ToggleAspect();
        Host.Bind(aspectButton);
        percentages = new[] { 25, 50, 100, 200 }.Select(n => Button(n + "%", () => Percentage(n))).ToArray();
        reset = Button("Defaults", Reset);
        apply = Button("Apply →", applyOperation);
        foreach (var (pair, _, _) in links)
        {
            pair.SetLinked(true);
            pair.LinkChanged += () => LinkChanged(pair);
        }
        aspect.Changed += AspectChanged;
        // Initial glyphs already represent the linked state.
        Update();
    }

    internal void Select(ImageOperation operation)
    {
        if (!editors.ContainsKey(operation)) throw new ArgumentException("Unknown operation.");
        if (ReferenceEquals(Selected, operation)) return;
        closePalette();
        WithdrawPreview();
        Selected = operation;
        linkError = null;
        preview = operation switch
        {
            CrossWaveOperation wave => new CrossWavePreview(wave, renderer),
            ResizeOperation r => new ResizePreview(r, aspect, renderer),
            _ => null
        };
        if (preview is not null)
        {
            preview.SetAspect(DocumentAspect);
            Host.Bind(preview.Layout, preview.Draw, null, preview);
        }
        Update();
        Host.InvalidateLayout();
    }

    internal static ParameterEditorKind DefaultKind(IParameter parameter) =>
        parameter.Meta.ValueType == typeof(rgba_f) ? ParameterEditorKind.Color :
        parameter.Meta.PermittedValues is { Count: > 0 } ? ParameterEditorKind.Choice :
        parameter.Meta.ValueType == typeof(int) || parameter.Meta.ValueType == typeof(float) ||
        parameter.Meta.ValueType == typeof(double) ? ParameterEditorKind.Numeric : ParameterEditorKind.Text;

    internal void SetContext(ImageDocument? document, bool busy)
    {
        if (!ReferenceEquals(activeDocument, document) && document is not null)
            aspect.SetSource(document.Image.Width, document.Image.Height);
        activeDocument = document;
        blocked = busy;
        preview?.SetAspect(DocumentAspect);
        Update();
    }

    internal void DocumentClosed(ImageDocument document)
    {
        foreach (var op in operations.OfType<InterpolateOperation>())
            if (ReferenceEquals(op.Secondary.Value, document)) op.Secondary.Value = null;
    }

    internal void Reset()
    {
        linkError = null;
        if (IsResize)
        {
            aspect.ResetSize();
            foreach (var editor in VisibleEditors())
            {
                if (IsDimension(editor.Parameter)) editor.Synchronize();
                else editor.Reset();
            }
        }
        else foreach (var editor in VisibleEditors().ToArray()) editor.Reset();
        foreach (var editor in editors[Selected].Except(VisibleEditors())) editor.Synchronize();
        Update();
    }

    internal void EditText(string id, string value) => editors[Selected].Single(e => e.Parameter.Id == id).EditText(value);
    internal void ChooseNext(string id) => editors[Selected].Single(e => e.Parameter.Id == id).ChooseNext();
    internal bool TextInput(string value)
    {
        if (IsResize && ColorEditor.TextInput(value)) return true;
        var editor = VisibleEditors().FirstOrDefault(e => e.Field?.IsFocused == true);
        if (editor?.Field is not { } field) return false;
        field.TextInput(value);
        return true;
    }

    private bool IsDimension(IParameter p) => ReferenceEquals(p, resize.Width) || ReferenceEquals(p, resize.Height);
    internal void ToggleAspect()
    {
        linkError = null;
        try { aspect.SetLinked(!aspect.IsLinked); }
        catch (ArgumentException error) { linkError = error.Message; }
        Update();
    }
    internal void Percentage(int value)
    {
        linkError = null;
        try
        {
            aspect.Percentage(value);
            foreach (var e in editors[resize].Where(e => IsDimension(e.Parameter))) e.Synchronize();
        }
        catch (ArgumentException error) { linkError = error.Message; }
        Update();
    }
    private void AspectChanged()
    {
        aspectGlyph.Image = IonLockGlyph.Create(aspect.IsLinked);
        foreach (var e in editors[resize].Where(e => IsDimension(e.Parameter))) e.Synchronize();
        Update();
    }

    private float DocumentAspect => activeDocument is { } d ? (float)d.Image.Width / d.Image.Height : 1;

    private (LinkedParameterPair Pair, CrystalImage Glyph, CrystalButton Button)? LinkFor(IParameter parameter)
    {
        foreach (var link in links)
            if (ReferenceEquals(parameter, link.Pair.First) || ReferenceEquals(parameter, link.Pair.Second)) return link;
        return null;
    }

    private IEnumerable<ParameterEditor> VisibleEditors() => editors[Selected].Where(e =>
    {
        var pair = LinkFor(e.Parameter)?.Pair;
        return pair is null || !pair.IsLinked || !ReferenceEquals(e.Parameter, pair.Second);
    });

    private void AddLink(string name, IParameter first, IParameter second)
    {
        var pair = new LinkedParameterPair(name, first, second);
        var glyph = new CrystalImage(IonLockGlyph.Create(true), ownsImage: true);
        var button = new CrystalButton(image: glyph)
        {
            Style = Ion.Button with { Padding = new SizeF(2, 2) },
            Cursor = new StandardCrystalCursor(CrystalCursor.Hand)
        };
        button.Activated += _ => ToggleLink(pair);
        Host.Bind(button);
        links.Add((pair, glyph, button));
    }

    private void ToggleLink(LinkedParameterPair pair)
    {
        linkError = null;
        try { pair.SetLinked(!pair.IsLinked); }
        catch (Exception error) { linkError = error.Message; }
        Update();
    }

    private void LinkChanged(LinkedParameterPair pair)
    {
        var link = links.Single(l => ReferenceEquals(l.Pair, pair));
        link.Glyph.Image = IonLockGlyph.Create(pair.IsLinked);
        foreach (var editor in editors.Values.SelectMany(e => e))
            if (ReferenceEquals(editor.Parameter, pair.First) || ReferenceEquals(editor.Parameter, pair.Second))
                editor.Synchronize();
        Host.InvalidateLayout();
        Update();
    }

    private void WithdrawPreview()
    {
        if (preview is null) return;
        Host.Unbind(preview.Layout);
        preview.Dispose();
        preview = null;
    }

    private void Update()
    {
        for (int i = 0; i < selectors.Length; i++)
        {
            var style = ReferenceEquals(operations[i], Selected) ? Ion.TabButton with { Border = Ion.Cyan, Background = Ion.Obsidian } : Ion.TabButton;
            if (selectors[i].Style != style) selectors[i].Style = style;
        }
        reset.Enabled = Selected.Parameters.Count > 0;
        apply.Enabled = activeDocument is not null && !blocked && ValidationError is null;
        redraw();
    }

    private CrystalButton Button(string text, Action action)
    {
        var label = new CrystalText(text, renderer);
        var button = new CrystalButton(label) { Style = Ion.TabButton, Cursor = new StandardCrystalCursor(CrystalCursor.Hand) };
        button.Activated += _ => action();
        buttons.Add((label, button));
        Host.Bind(button);
        return button;
    }

    private static LayoutParticipant Fill(string name, Action<RectangleF> place) =>
        new((o, size, _) => [new(o, size, name)], (p, at) => place(new(at.X, at.Y, p.Size.Width, p.Size.Height)));

    // The inspector asks for the space its active presentation needs, not a fixed
    // fraction of a maximized window. The preview shares the control rows when wide.
    private const float RowHeight = 26;
    private const float MaximumContentWidth = 1240;
    private const float CompactWidth = 1000;

    private (int Columns, int Rows, bool Compact, bool SidePreview, float PreviewHeight) LayoutMetrics(float width, int count)
    {
        int columns = width >= 670 ? selectors.Length : 4;
        int selectorRows = (selectors.Length + columns - 1) / columns;
        bool compact = preview is not null && width >= CompactWidth && (IsResize || Selected is CrossWaveOperation);
        bool sidePreview = preview is not null && width >= 700;
        // Resize: four dimensions/choices, shortcuts, actions; RGBA: six rows.
        // CrossWave: two groups of up to four rows, then actions.
        int rows = compact ? (IsResize ? 6 : 5) : count + 1 + (IsResize ? 6 : 0);
        return (columns, selectorRows + 1 + rows, compact, sidePreview,
            preview is not null && !sidePreview ? 100 : 0);
    }

    internal float PreferredHeight(float width)
    {
        var metrics = LayoutMetrics(width, VisibleParameterCount);
        return RowHeight * metrics.Rows + metrics.PreviewHeight;
    }

    private IEnumerable<LayoutProposition> Suggest(LayoutParticipant owner, (float Width, float Height) size, LayoutOrientation orientation)
    {
        var slots = new List<LayoutSlot>();
        // Keep fields and buttons within comfortable reach on very wide monitors.
        float w = Math.Min(size.Width, MaximumContentWidth), h = size.Height;
        float origin = (size.Width - w) / 2;
        var current = VisibleEditors().ToArray();
        var metrics = LayoutMetrics(w, current.Length);
        int selectorRows = (selectors.Length + metrics.Columns - 1) / metrics.Columns;
        float previewHeight = Math.Min(metrics.PreviewHeight, h * (IsResize ? .18f : .28f));
        float row = Math.Min(RowHeight, Math.Max(0, h - previewHeight) / metrics.Rows);
        for (int i = 0; i < selectors.Length; i++)
        {
            int line = i / metrics.Columns;
            int count = Math.Min(metrics.Columns, selectors.Length - line * metrics.Columns);
            Add(selectors[i].Layout, (i % metrics.Columns) * w / count, line * row, w / count - 2, row);
        }
        float y = row * selectorRows;
        Add(details, 4, y, w - 8, row);
        y += row;
        float contentTop = y;

        if (metrics.Compact)
        {
            // Independent columns, rather than a tall list. Keep related controls
            // together even when an equality pair is unlocked.
            float leftWidth = w * .34f, middleWidth = w * .36f;
            if (IsResize)
            {
                var color = current.Single(e => e.Kind == ParameterEditorKind.Color);
                foreach (var editor in current.Where(e => !ReferenceEquals(e, color)))
                {
                    AddEditor(editor, 0, y, leftWidth);
                    y += row;
                }
                AddShortcuts(0, y, leftWidth);
                AddEditor(color, leftWidth, contentTop, middleWidth);
                AddActions(0, y + row, leftWidth);
            }
            else
            {
                var left = current.Where(e => LinkFor(e.Parameter) is not null).ToArray();
                var middle = current.Where(e => LinkFor(e.Parameter) is null).ToArray();
                for (int i = 0; i < left.Length; i++)
                    AddEditor(left[i], 0, contentTop + i * row, leftWidth);
                for (int i = 0; i < middle.Length; i++)
                    AddEditor(middle[i], leftWidth, contentTop + i * row, middleWidth);
                AddActions(0, contentTop + Math.Max(left.Length, middle.Length) * row, leftWidth + middleWidth);
            }
            float previewX = leftWidth + middleWidth;
            Add(preview!.Layout, previewX + 4, contentTop, w - previewX - 8, h - contentTop);
        }
        else
        {
            float controlsWidth = metrics.SidePreview ? w * .60f : preview is null ? Math.Min(w, 620) : w;
            foreach (var editor in current)
            {
                AddEditor(editor, 0, y, controlsWidth);
                y += editor.Kind == ParameterEditorKind.Color ? 6 * row : row;
            }
            if (IsResize) { AddShortcuts(0, y, controlsWidth); y += row; }
            AddActions(0, y, controlsWidth);
            y += row;
            if (preview is not null)
            {
                if (metrics.SidePreview) Add(preview.Layout, controlsWidth + 4, contentTop, w - controlsWidth - 8, h - contentTop);
                else Add(preview.Layout, 4, y, w - 8, h - y);
            }
        }
        yield return new(owner, size, "Operation inspector", orientation, slots);

        void AddEditor(ParameterEditor editor, float x, float top, float width)
        {
            if (editor.Kind == ParameterEditorKind.Color)
            {
                Add(editor.Label, x + 4, top, width - 8, row);
                Add(editor.Layout, x + 4, top + row, width - 8, 5 * row);
                return;
            }
            var link = LinkFor(editor.Parameter);
            bool aspectToggle = IsResize && ReferenceEquals(editor.Parameter, resize.Width);
            bool showToggle = link is { } l && ReferenceEquals(editor.Parameter, l.Pair.First);
            float toggleWidth = (showToggle || aspectToggle) ? Math.Min(30, width / 7) : 0;
            float labelWidth = width * .53f;
            Add(editor.Label, x + 4, top, labelWidth - 4, row);
            Add(editor.Layout, x + labelWidth, top, width - labelWidth - toggleWidth - 4, row);
            if (showToggle) Add(link!.Value.Button.Layout, x + width - toggleWidth, top, toggleWidth, row);
            if (aspectToggle) Add(aspectButton.Layout, x + width - toggleWidth, top, toggleWidth, row);
        }

        void AddShortcuts(float x, float top, float width)
        {
            for (int i = 0; i < percentages.Length; i++)
                Add(percentages[i].Layout, x + width * i / percentages.Length, top, width / percentages.Length - 2, row);
        }

        void AddActions(float x, float top, float width)
        {
            Add(reset.Layout, x + 4, top, Math.Min(140, width / 2 - 4), row);
            Add(apply.Layout, x + Math.Max(width / 2, width - 150), top, Math.Min(150, width / 2), row);
        }

        void Add(ILayoutParticipant layout, float x, float top, float width, float height)
        {
            if (width > 0 && height > 0 && layout.Suggest((width, height)).FirstOrDefault() is { } p)
                slots.Add(new(p, (origin + x, top)));
        }
    }

    private static void Arrange(LayoutProposition plan, (float X, float Y) at)
    {
        foreach (var slot in plan.Children)
            slot.Proposition.Participant.Arrange(slot.Proposition, (at.X + slot.Offset.X, at.Y + slot.Offset.Y));
    }

    private void DrawDetails(SKCanvas canvas)
    {
        string? error = ValidationError ?? linkError;
        DrawText(canvas, detailBounds, error ?? Selected.Description, error is null ? Ion.Violet : Ion.Amber);
    }

    private void DrawText(SKCanvas canvas, RectangleF area, string text, SKColor color)
    {
        if (area.Width <= 0 || area.Height <= 0) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(new SKRect(area.Left, area.Top, area.Right, area.Bottom));
        using var paint = new SKPaint { IsAntialias = true, Color = color };
        using var font = new SKFont(renderer.GetTypeface(Ion.Family), Math.Min(area.Width < 220 ? 11 : 13, area.Height * .75f));
        canvas.DrawText(text, area.Left + 3, area.Top + (area.Height + font.Size) * .5f - 1, font, paint);
    }

    public void Dispose()
    {
        WithdrawPreview();
        Host.Dispose();
        aspect.Changed -= AspectChanged;
        aspect.Dispose();
        aspectButton.Dispose(); aspectGlyph.Dispose();
        foreach (var (pair, glyph, button) in links) { pair.Dispose(); button.Dispose(); glyph.Dispose(); }
        foreach (var editor in editors.Values.SelectMany(x => x)) editor.Dispose();
        foreach (var (text, button) in buttons) { button.Dispose(); text.Dispose(); }
    }

    private sealed class ParameterEditor : IDisposable
    {
        private readonly OperationInspector inspector;
        private readonly CrystalText? choiceText;
        private readonly CrystalButton? decrement, increment;
        private bool updating;
        private RectangleF labelBounds;
        internal IParameter Parameter { get; }
        internal ParameterEditorKind Kind { get; }
        internal CrystalTextEditor? Field { get; }
        internal ILayoutParticipant Label { get; }
        internal ILayoutParticipant Layout { get; }
        private string? error;
        internal string? Error { get => Color?.Error ?? error; private set => error = value; }
        internal ColorParameterEditor? Color { get; }

        internal ParameterEditor(OperationInspector inspector, IParameter parameter, Func<CrystalTextEditor> createEditor, ParameterEditorKind kind)
        {
            this.inspector = inspector;
            Parameter = parameter;
            Kind = kind;
            Label = Fill("Parameter label", r => labelBounds = r);
            inspector.Host.Bind(Label, DrawLabel);
            if (kind == ParameterEditorKind.Color && parameter is Parameter<rgba_f> color)
            {
                Color = new(color, inspector.renderer, createEditor,
                    inspector.Update,
                    inspector.showPalette);
                inspector.Host.Bind(Color.Host);
                Layout = Color.Host.Layout;
            }
            else if (kind == ParameterEditorKind.Choice)
            {
                var choice = inspector.Button(Format(parameter.UntypedValue) + " ▸", ChooseNext);
                choice.Enabled = !parameter.IsReadOnly;
                choiceText = inspector.buttons[^1].Text;
                Layout = choice.Layout;
            }
            else if (kind == ParameterEditorKind.ActiveDocument)
            {
                Layout = inspector.Button("Use active tab", CaptureActive).Layout;
            }
            else
            {
                Field = createEditor();
                Field.Padding = new SizeF(5, 1);
                Field.IsReadOnly = parameter.IsReadOnly;
                var fieldLayout = Fill("Parameter value", r => Field.Bounds = r);
                inspector.Host.Bind(fieldLayout, Field.OnDraw, Field, Field);
                Field.Text = Format(parameter.UntypedValue);
                Field.Changed += TextChanged;
                if (kind == ParameterEditorKind.IntegerStepper)
                {
                    decrement = inspector.Button("−", () => Step(-1));
                    increment = inspector.Button("+", () => Step(1));
                    Layout = new LayoutParticipant((owner, size, orientation) =>
                    {
                        var slots = new List<LayoutSlot>();
                        float button = Math.Min(32, size.Width / 4);
                        Add(decrement.Layout, 0, button);
                        Add(fieldLayout, button, size.Width - 2 * button);
                        Add(increment.Layout, size.Width - button, button);
                        return [new(owner, size, "Stepper", orientation, slots)];
                        void Add(ILayoutParticipant layout, float x, float width)
                        {
                            if (width > 0 && size.Height > 0 && layout.Suggest((width, size.Height)).FirstOrDefault() is { } plan)
                                slots.Add(new(plan, (x, 0)));
                        }
                    }, Arrange);
                    UpdateStepButtons();
                }
                else Layout = fieldLayout;
            }
            Error = Parameter.Validate(Parameter.UntypedValue);
            if (Color is null) Parameter.ValueChanged += ValueChanged;
        }

        private static string Format(object? value) => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

        private void DrawLabel(SKCanvas canvas)
        {
            var pair = inspector.LinkFor(Parameter)?.Pair;
            bool linked = pair?.IsLinked == true;
            string label = linked ? pair!.Name + " X/Y" : Parameter.Meta.Name;
            if (linked) label += " (relative)";
            else if (Parameter.Meta.Units is { } units) label += " (" + units + ")";
            if (Parameter.Meta.Range is { } range) label += $"  [{Format(range.Minimum)}–{Format(range.Maximum)}]";
            if (Kind == ParameterEditorKind.ActiveDocument)
                label += ": " + (Parameter.UntypedValue as ImageDocument)?.Title.Replace('\n', ' ').Replace('\r', ' ');
            if (Kind == ParameterEditorKind.ActiveDocument && Parameter.UntypedValue is null) label += "not captured";
            inspector.DrawText(canvas, labelBounds, label, Ion.Foreground);
        }

        internal void EditText(string text)
        {
            if (Field is null) throw new InvalidOperationException("Not a text parameter.");
            Field.Text = text;
        }

        private void TextChanged()
        {
            if (updating) return;
            string text = Field!.Text;
            object? value = null;
            if (Kind == ParameterEditorKind.Text && Parameter.Meta.ValueType == typeof(string)) value = text;
            else if (Parameter.Meta.ValueType == typeof(int) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i))
                value = i;
            else if (Parameter.Meta.ValueType == typeof(float) && float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float f))
                value = f;
            else if (Parameter.Meta.ValueType == typeof(double) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
                value = d;
            if (value is null)
            {
                Error = $"Enter a valid {Parameter.Meta.Name.ToLowerInvariant()}.";
                inspector.Update();
                return;
            }
            Commit(value, preserveDraft: true);
        }

        private void Commit(object? value, bool preserveDraft = false)
        {
            inspector.linkError = null;
            var pair = inspector.LinkFor(Parameter)?.Pair;
            bool dimension = inspector.IsDimension(Parameter);
            Error = pair?.IsLinked == true ? pair.Validate(value) : Parameter.Validate(value);
            if (Error is null && dimension && value is int size)
                Error = inspector.aspect.Validate(ReferenceEquals(Parameter, inspector.resize.Width), size);
            if (Error is null)
            {
                updating = true;
                try
                {
                    if (dimension && value is int sizeValue)
                        inspector.aspect.Edit(ReferenceEquals(Parameter, inspector.resize.Width), sizeValue);
                    else if (pair?.IsLinked == true) pair.Set(value);
                    else Parameter.UntypedValue = value;
                    object? actual = Parameter.UntypedValue;
                    if (!preserveDraft || !Equals(actual, value)) Synchronize();
                }
                catch (Exception error) { Error = error.Message; }
                finally { updating = false; }
            }
            UpdateStepButtons();
            inspector.Update();
        }

        private void ValueChanged(IParameter _)
        {
            if (updating) return;
            Synchronize();
            inspector.Update();
        }

        internal void Synchronize()
        {
            bool earlier = updating;
            updating = true;
            try
            {
                if (Color is not null) Color.Synchronize();
                var actual = Parameter.UntypedValue;
                Error = Parameter.Validate(actual);
                if (Field is not null) Field.Text = Format(actual);
                if (choiceText is not null) choiceText.Text = Format(actual) + " ▸";
                UpdateStepButtons();
            }
            finally { updating = earlier; }
        }

        private void UpdateStepButtons()
        {
            if (decrement is null || increment is null || Parameter.UntypedValue is not int n) return;
            decrement.Enabled = !Parameter.IsReadOnly && n > int.MinValue && Parameter.Validate(n - 1) is null;
            increment.Enabled = !Parameter.IsReadOnly && n < int.MaxValue && Parameter.Validate(n + 1) is null;
        }

        internal void Step(int delta)
        {
            if (Kind != ParameterEditorKind.IntegerStepper || Parameter.UntypedValue is not int n)
                throw new InvalidOperationException("Not an integer stepper.");
            long next = (long)n + delta;
            if (next is >= int.MinValue and <= int.MaxValue && Parameter.Validate((int)next) is null)
                Commit((int)next);
        }

        internal void CaptureActive()
        {
            if (Kind != ParameterEditorKind.ActiveDocument) throw new InvalidOperationException("Not a document selector.");
            if (inspector.activeDocument is not null) Commit(inspector.activeDocument);
        }

        internal void ChooseNext()
        {
            var choices = Parameter.Meta.PermittedValues ?? throw new InvalidOperationException("Not a choice parameter.");
            int index = Array.FindIndex(choices.ToArray(), v => Equals(v, Parameter.UntypedValue));
            Commit(choices[(index + 1) % choices.Count]);
        }

        internal void Reset()
        {
            Commit(Parameter.Meta.DefaultValue);
            if (Error is null) Synchronize();
        }

        public void Dispose()
        {
            Parameter.ValueChanged -= ValueChanged;
            Color?.Dispose();
            if (Field is not null) { Field.Changed -= TextChanged; Field.Dispose(); }
        }
    }
}
