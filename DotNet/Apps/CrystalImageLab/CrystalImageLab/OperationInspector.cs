using System.Drawing;
using System.Globalization;
using CrystalCatalystLibrary.net;
using CrystalImageLab.Operations;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Pilot editor policy; semantic metadata remains independent of Crystal.</summary>
internal sealed class OperationInspector : IDisposable
{
    private readonly AnsiSkiaRenderer renderer;
    private readonly Action redraw;
    private readonly ImageOperation[] operations = ImageOperations.Create();
    private readonly List<(CrystalText Text, CrystalButton Button)> buttons = [];
    private readonly Dictionary<ImageOperation, ParameterEditor[]> editors = [];
    private readonly CrystalButton[] selectors;
    private readonly CrystalButton reset, apply;
    private readonly LayoutParticipant details;
    private RectangleF detailBounds;
    private bool hasDocument;
    internal ImageOperation Selected { get; private set; }
    internal IReadOnlyList<ImageOperation> Operations => operations;
    internal CrystalLayoutHost Host { get; }
    internal string? ValidationError => editors[Selected].Select(e => e.Error).FirstOrDefault(e => e is not null);

    internal OperationInspector(AnsiSkiaRenderer renderer, Func<CrystalTextEditor> createEditor, Action applyOperation, Action redraw)
    {
        this.renderer = renderer;
        this.redraw = redraw;
        Selected = operations[0];
        Host = new(new LayoutParticipant(Suggest, Arrange)) { Background = Ion.Graphite };
        selectors = operations.Select(op => Button(op.Name, () => Select(op))).ToArray();
        details = Fill("Operation description", bounds => detailBounds = bounds);
        Host.Bind(details, DrawDetails);
        foreach (var operation in operations)
            editors.Add(operation, operation.Parameters.Select(p => new ParameterEditor(this, p, createEditor)).ToArray());
        reset = Button("Defaults", Reset);
        apply = Button("Apply →", applyOperation);
        Update();
    }

    internal void Select(ImageOperation operation)
    {
        if (!editors.ContainsKey(operation)) throw new ArgumentException("Unknown operation.");
        if (ReferenceEquals(Selected, operation)) return;
        Selected = operation;
        Update();
        Host.InvalidateLayout();
    }

    internal void SetHasDocument(bool value) { hasDocument = value; Update(); }

    internal void Reset()
    {
        foreach (var editor in editors[Selected]) editor.Reset();
        Update();
    }

    internal void EditText(string id, string value) => editors[Selected].Single(e => e.Parameter.Id == id).EditText(value);
    internal void ChooseNext(string id) => editors[Selected].Single(e => e.Parameter.Id == id).ChooseNext();
    internal bool TextInput(string value)
    {
        var editor = editors[Selected].FirstOrDefault(e => e.Field?.IsFocused == true);
        if (editor?.Field is not { } field) return false;
        field.TextInput(value);
        return true;
    }

    private void Update()
    {
        for (int i = 0; i < selectors.Length; i++)
        {
            var style = ReferenceEquals(operations[i], Selected) ? Ion.TabButton with { Border = Ion.Cyan, Background = Ion.Obsidian } : Ion.TabButton;
            if (selectors[i].Style != style) selectors[i].Style = style;
        }
        reset.Enabled = Selected.Parameters.Count > 0;
        apply.Enabled = hasDocument && ValidationError is null;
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

    private IEnumerable<LayoutProposition> Suggest(LayoutParticipant owner, (float Width, float Height) size, LayoutOrientation orientation)
    {
        var slots = new List<LayoutSlot>();
        float w = size.Width, h = size.Height;
        var current = editors[Selected];
        float row = Math.Min(32, h / (3 + Math.Max(1, current.Length)));
        float y = 0;
        for (int i = 0; i < selectors.Length; i++)
            Add(selectors[i].Layout, i * w / selectors.Length, y, w / selectors.Length - 2, row);
        y += row;
        Add(details, 4, y, w - 8, row);
        y += row;
        foreach (var editor in current)
        {
            float labelWidth = w * .56f;
            Add(editor.Label, 4, y, labelWidth - 4, row);
            Add(editor.Layout, labelWidth, y, w - labelWidth - 4, row);
            y += row;
        }
        if (current.Length == 0) y += row;
        Add(reset.Layout, 4, y, Math.Min(140, w / 2 - 4), row);
        Add(apply.Layout, Math.Max(w / 2, w - 150), y, Math.Min(150, w / 2), row);
        yield return new(owner, size, "Operation inspector", orientation, slots);

        void Add(ILayoutParticipant layout, float x, float top, float width, float height)
        {
            if (width > 0 && height > 0 && layout.Suggest((width, height)).FirstOrDefault() is { } p)
                slots.Add(new(p, (x, top)));
        }
    }

    private static void Arrange(LayoutProposition plan, (float X, float Y) at)
    {
        foreach (var slot in plan.Children)
            slot.Proposition.Participant.Arrange(slot.Proposition, (at.X + slot.Offset.X, at.Y + slot.Offset.Y));
    }

    private void DrawDetails(SKCanvas canvas)
    {
        string text = ValidationError ?? Selected.Description;
        DrawText(canvas, detailBounds, text, ValidationError is null ? Ion.Violet : Ion.Amber);
    }

    private void DrawText(SKCanvas canvas, RectangleF area, string text, SKColor color)
    {
        if (area.Width <= 0 || area.Height <= 0) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(new SKRect(area.Left, area.Top, area.Right, area.Bottom));
        using var paint = new SKPaint { IsAntialias = true, Color = color };
        using var font = new SKFont(renderer.GetTypeface(Ion.Family), 13);
        canvas.DrawText(text, area.Left + 3, area.Top + Math.Min(19, area.Height), font, paint);
    }

    public void Dispose()
    {
        Host.Dispose();
        foreach (var editor in editors.Values.SelectMany(x => x)) editor.Field?.Dispose();
        foreach (var (text, button) in buttons) { button.Dispose(); text.Dispose(); }
    }

    private sealed class ParameterEditor
    {
        private readonly OperationInspector inspector;
        private readonly CrystalText? choiceText;
        private bool updating;
        private RectangleF labelBounds;
        internal IParameter Parameter { get; }
        internal CrystalTextEditor? Field { get; }
        internal ILayoutParticipant Label { get; }
        internal ILayoutParticipant Layout { get; }
        internal string? Error { get; private set; }

        internal ParameterEditor(OperationInspector inspector, IParameter parameter, Func<CrystalTextEditor> createEditor)
        {
            this.inspector = inspector;
            Parameter = parameter;
            Label = Fill("Parameter label", r => labelBounds = r);
            inspector.Host.Bind(Label, DrawLabel);
            if (parameter.Meta.PermittedValues is { Count: > 0 })
            {
                var choice = inspector.Button(Format(parameter.UntypedValue) + " ▸", ChooseNext);
                choiceText = inspector.buttons[^1].Text;
                Layout = choice.Layout;
            }
            else
            {
                Field = createEditor();
                Layout = Fill("Parameter value", r => Field.Bounds = r);
                inspector.Host.Bind(Layout, Field.OnDraw, Field, Field);
                Field.Text = Format(parameter.UntypedValue);
                Field.Changed += TextChanged;
            }
        }

        private static string Format(object? value) => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

        private void DrawLabel(SKCanvas canvas)
        {
            string label = Parameter.Meta.Name;
            if (Parameter.Meta.Units is { } units) label += " (" + units + ")";
            if (Parameter.Meta.Range is { } range) label += $"  [{Format(range.Minimum)}–{Format(range.Maximum)}]";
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
            if (Parameter.Meta.ValueType == typeof(int) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i))
                value = i;
            else if (Parameter.Meta.ValueType == typeof(float) && float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float f))
                value = f;
            Error = value is null ? $"Enter a valid {Parameter.Meta.Name.ToLowerInvariant()}." : Parameter.Validate(value);
            if (Error is null) Parameter.UntypedValue = value;
            inspector.Update();
        }

        internal void ChooseNext()
        {
            var choices = Parameter.Meta.PermittedValues ?? throw new InvalidOperationException("Not a choice parameter.");
            int index = Array.FindIndex(choices.ToArray(), v => Equals(v, Parameter.UntypedValue));
            Parameter.UntypedValue = choices[(index + 1) % choices.Count];
            choiceText!.Text = Format(Parameter.UntypedValue) + " ▸";
            inspector.Update();
        }

        internal void Reset()
        {
            Parameter.Reset();
            Error = null;
            updating = true;
            try
            {
                if (Field is not null) Field.Text = Format(Parameter.UntypedValue);
                if (choiceText is not null) choiceText.Text = Format(Parameter.UntypedValue) + " ▸";
            }
            finally { updating = false; }
        }
    }
}
