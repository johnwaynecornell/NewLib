using System.Drawing;
using CrystalSkia.net;
using SkiaSharp;
using CrystalLayout;

namespace CrystalImageLab;

internal static class Ion
{
    internal static SKImage LockGlyph(bool linked) =>
        CrystalLockGlyph.CreateImage(linked, linked ? Cyan : Violet, Obsidian);

    internal static readonly SKColor Obsidian = SKColor.Parse("#10141C");
    internal static readonly SKColor Graphite = SKColor.Parse("#191F29");
    internal static readonly SKColor Cyan = SKColor.Parse("#58F6DD");
    internal static readonly SKColor Violet = SKColor.Parse("#B48CFF");
    internal static readonly SKColor Amber = SKColor.Parse("#FFB86B");
    internal static readonly SKColor Foreground = SKColor.Parse("#E4E9F0");
    internal static readonly SKColor Secondary = SKColor.Parse("#9BA8B7");
    internal static readonly SKColor Border = SKColor.Parse("#35414E");
    internal static readonly SKColor Viewport = SKColor.Parse("#262626");
    internal static string Family => OperatingSystem.IsWindows() ? "Segoe UI" : "DejaVu Sans";
    internal static CrystalCommandMenuStyle ContextMenu { get; } = new()
    {
        Width = 265, HeaderHeight = 29, RowHeight = 28, Padding = 6, CornerRadius = 5,
        Background = Graphite, Border = Cyan, Foreground = Foreground,
        Disabled = Secondary, Highlight = Border, Shortcut = Violet
    };
    internal static CrystalButtonStyle Button { get; } = new()
    {
        Background = Graphite, HoverBackground = SKColor.Parse("#26383C"),
        PressedBackground = Obsidian, DisabledBackground = Obsidian,
        Border = Border, FocusBorder = Cyan, CornerRadius = 5,
        Font = new() { Family = Family, Foreground = Foreground, SuggestedFontSize = 14 },
        Padding = new SizeF(12, 5)
    };
    internal static CrystalButtonStyle TabButton { get; } = Button with
    {
        Background = SKColors.Transparent, Border = SKColors.Transparent, Padding = new SizeF(6, 2),
        CornerRadius = 3
    };
    internal static CrystalListStyle Tabs { get; } = new()
    {
        Background = Graphite, Border = Border, Current = Secondary, Chosen = Cyan,
        Hover = SKColor.Parse("#26383C"), Unfulfilled = Amber, Padding = new SizeF(3, 3)
    };
    internal static CrystalScrollBarStyle TabScroll { get; } = new()
    {
        BackgroundColor = ToColor(Obsidian), ThumbColor = ToColor(Border),
        ThumbHoverColor = ToColor(Secondary), ThumbDragColor = ToColor(Cyan)
    };
    internal static void DrawTabOverlay(SKCanvas canvas, CrystalListItemVisual visual)
    {
        using var paint = new SKPaint { Color = visual.IsChosen ? Cyan : visual.IsCurrent ? Secondary : SKColors.Transparent };
        if (visual.IsChosen)
            canvas.DrawRect(SKRect.Create(visual.Allocation.Left, visual.Allocation.Bottom - 2, visual.Allocation.Width, 2), paint);
        else if (visual.IsCurrent)
        {
            paint.Style = SKPaintStyle.Stroke;
            paint.StrokeWidth = 1;
            var rect = visual.Allocation;
            rect.Inflate(-.5f, -.5f);
            canvas.DrawRect(rect, paint);
        }
    }
    internal static Color ToColor(SKColor c) => Color.FromArgb(c.Alpha, c.Red, c.Green, c.Blue);
}
