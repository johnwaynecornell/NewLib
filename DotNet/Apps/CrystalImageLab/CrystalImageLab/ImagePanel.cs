using System.Drawing;
using System.Text;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using NewLib;
using SkiaSharp;

namespace CrystalImageLab;

internal sealed class ImagePanel : ICrystalPanel
{
    private readonly AnsiSkiaRenderer renderer = new() { FontFamily = Ion.Family, FontSize = 15 };
    private readonly CrystalTextEditor input, output;
    private readonly CrystalText openLabel, saveLabel;
    private readonly CrystalButton open, save;
    private readonly LayoutParticipant header, inputLayout, outputLayout, viewport, footer;
    private RectangleF headerArea, viewArea, footerArea;
    private FEisel? image;
    private string? source;
    private string status = "Enter or paste an image path, then choose Open.";
    private bool failure, disposed;

    public ImagePanel(CrystalPanelServices services, string? initialPath)
    {
        input = CreateEditor(services);
        output = CreateEditor(services);
        openLabel = new("Open", renderer);
        saveLabel = new("Save PNG", renderer);
        open = CreateButton(openLabel, Open);
        save = CreateButton(saveLabel, Save);
        save.Enabled = false;
        header = Fill("Title", r => headerArea = r);
        inputLayout = Fill("Input path", r => input.Bounds = r);
        outputLayout = Fill("Output path", r => output.Bounds = r);
        viewport = Fill("Image viewport", r => viewArea = r);
        footer = Fill("Image information", r => footerArea = r);
        Host = new(new LayoutParticipant(Suggest, Arrange));
        Host.Bind(header, DrawHeader);
        Host.Bind(inputLayout, input.OnDraw, input, input);
        Host.Bind(outputLayout, output.OnDraw, output, output);
        Host.Bind(open);
        Host.Bind(save);
        Host.Bind(viewport, DrawImage);
        Host.Bind(footer, DrawFooter);

        if (initialPath is not null)
        {
            input.Text = initialPath;
            Open();
        }
    }

    public CrystalLayoutHost Host { get; }
    event Action? ICrystalInvalidation.LayoutChanged { add { } remove { } }
    public event Action? RedrawRequested;

    private CrystalTextEditor CreateEditor(CrystalPanelServices services)
    {
        var editor = new CrystalTextEditor(RectangleF.Empty, renderer)
        {
            MultiLine = false,
            Padding = new SizeF(8, 5),
            BackgroundColor = Ion.ToColor(Ion.Graphite),
            TextColor = Ion.ToColor(Ion.Foreground),
            AccentColor = Ion.ToColor(Ion.Cyan),
            SelectionColor = Ion.ToColor(Ion.Border),
            WriteClipboardText = services.WriteClipboard
        };
        editor.RequestClipboardText = () =>
        {
            if (editor.IsFocused && services.ReadClipboard?.Invoke() is { } text)
                editor.Paste(text.Replace("\r", "").Replace("\n", "").Replace("\0", ""));
        };
        return editor;
    }

    private static CrystalButton CreateButton(CrystalText label, Action action)
    {
        var button = new CrystalButton(label)
        {
            Style = Ion.Button,
            Cursor = new StandardCrystalCursor(CrystalCursor.Hand)
        };
        button.Activated += _ => action();
        return button;
    }

    private static LayoutParticipant Fill(string name, Action<RectangleF> place) =>
        new((owner, available, _) => [new(owner, available, name)],
            (plan, at) => place(new(at.X, at.Y, plan.Size.Width, plan.Size.Height)));

    private IEnumerable<LayoutProposition> Suggest(LayoutParticipant owner,
        (float Width, float Height) size, LayoutOrientation orientation)
    {
        var slots = new List<LayoutSlot>();
        float headerHeight = Math.Min(48, size.Height / 5);
        float rowHeight = Math.Min(38, size.Height / 6);
        float footerHeight = Math.Min(62, size.Height / 5);
        float bodyHeight = Math.Max(0, size.Height - headerHeight - 2 * rowHeight - footerHeight);
        float y = 0;
        Add(header, 0, y, size.Width, headerHeight);
        y += headerHeight;
        Row(inputLayout, open.Layout);
        Row(outputLayout, save.Layout);
        Add(viewport, 0, y, size.Width, bodyHeight);
        y += bodyHeight;
        Add(footer, 0, y, size.Width, footerHeight);
        yield return new(owner, size, "CrystalImageLab", orientation, slots);

        void Row(ILayoutParticipant field, ILayoutParticipant button)
        {
            float buttonWidth = Math.Min(120, size.Width / 2);
            float gap = Math.Min(8, size.Width / 10);
            float height = Math.Max(0, rowHeight - Math.Min(4, rowHeight / 4));
            Add(field, 0, y, Math.Max(0, size.Width - buttonWidth - gap), height);
            Add(button, size.Width - buttonWidth, y, buttonWidth, height);
            y += rowHeight;
        }

        void Add(ILayoutParticipant item, float x, float top, float width, float height)
        {
            if (width > 0 && height > 0 &&
                item.Suggest((width, height)).FirstOrDefault() is { } plan)
                slots.Add(new(plan, (x, top)));
        }
    }

    private static void Arrange(LayoutProposition plan, (float X, float Y) at)
    {
        foreach (var slot in plan.Children)
            new LayoutPlacement(slot.Proposition, (at.X + slot.Offset.X, at.Y + slot.Offset.Y)).Arrange();
    }

    private void Open()
    {
        try
        {
            string path = Path.GetFullPath(input.Text.Trim());
            var opened = WorkingImage.Open(path);
            string destination = Path.Combine(Path.GetDirectoryName(path)!, Path.GetFileNameWithoutExtension(path) + "-export.png");
            image = opened;
            source = path;
            output.Text = destination;
            save.Enabled = true;
            ShowStatus("Opened image. Edit the output path to export an 8-bit PNG.");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Report("Open failed: " + e.Message, true);
        }
    }

    private void Save()
    {
        if (image is null) return;
        try
        {
            string path = Path.GetFullPath(output.Text.Trim());
            // The initial exporter is deliberately non-destructive. Do not replace the input file.
            if (string.Equals(path, source, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                throw new IOException("Choose a path different from the source image.");
            WorkingImage.SavePng(image, path);
            ShowStatus("Saved PNG: " + path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Report("Save failed: " + e.Message, true);
        }
    }

    public void ShowStatus(string message) => Report(message, false);

    private void Report(string message, bool error)
    {
        status = message;
        failure = error;
        RedrawRequested?.Invoke();
    }

    private void DrawHeader(SKCanvas canvas)
    {
        DrawText(canvas, headerArea, "CrystalImageLab", 24, Ion.Cyan, 27);
        DrawText(canvas, headerArea, "ION  /  Floating-point image workspace", 12, Ion.Secondary, 44);
    }

    private void DrawImage(SKCanvas canvas)
    {
        var area = ToRect(viewArea);
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(area);
        using var paint = new SKPaint { Color = Ion.Viewport };
        canvas.DrawRect(area, paint);
        if (image is null)
        {
            DrawText(canvas, viewArea, "Open an image to begin", 16, Ion.Secondary, 28);
            return;
        }
        var fitted = WorkingImage.Fit(area, image.Width, image.Height);
        if (fitted.Width > 0 && fitted.Height > 0)
            WorkingImage.Draw(canvas, image, fitted);
    }

    private void DrawFooter(SKCanvas canvas)
    {
        string info = image is null ? "No image loaded" :
            $"{Path.GetFileName(source)}  |  {image.Width} × {image.Height}  |  {image.PixelFormat}  |  straight alpha";
        DrawText(canvas, footerArea, info, 14, Ion.Violet, 21);
        DrawText(canvas, footerArea, status, 13, failure ? Ion.Amber : Ion.Secondary, 43);
    }

    private void DrawText(SKCanvas canvas, RectangleF area, string value, float size, SKColor color, float baseline)
    {
        if (area.Width <= 0 || area.Height <= 0) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(ToRect(area));
        using var paint = new SKPaint { IsAntialias = true, Color = color };
        using var font = new SKFont(renderer.GetTypeface(Ion.Family), size);
        canvas.DrawText(value, area.Left + 4, area.Top + baseline, font, paint);
    }

    private static SKRect ToRect(RectangleF area) => new(area.Left, area.Top, area.Right, area.Bottom);

    public bool Handle(CrystalPanelKey key)
    {
        if (key.OtherModifiers || key.Control) return false;
        if (key.Key == KeyCode.Enter)
        {
            if (input.IsFocused) { Open(); return true; }
            if (output.IsFocused) { Save(); return true; }
        }
        int code = (int)key.Key;
        if (!OperatingSystem.IsWindows() && (code & unchecked((int)0xff000000)) == 0x01000000)
            code &= 0x00ffffff;
        else if (OperatingSystem.IsWindows() ? code >= 0xfe00 : code > 0xff) return false;
        if (!Rune.TryCreate(code, out var rune) || Rune.IsControl(rune) || code is 0x2028 or 0x2029)
            return false;
        if (input.IsFocused) { input.TextInput(rune.ToString()); return true; }
        if (output.IsFocused) { output.TextInput(rune.ToString()); return true; }
        return false;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        Host.Dispose();
        open.Dispose();
        save.Dispose();
        openLabel.Dispose();
        saveLabel.Dispose();
        input.Dispose();
        output.Dispose();
        foreach (var typeface in renderer.TypefaceCache.Values.Distinct()) typeface.Dispose();
        renderer.TypefaceCache.Clear();
        image = null; // Managed FEisel, no ownership of native resources between calls.
    }
}
