using System.Drawing;
using CrystalSkia.net;
using SkiaSharp;

namespace CrystalImageLab;

internal static class Ion
{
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
    internal static CrystalButtonStyle Button { get; } = new()
    {
        Background = Graphite, HoverBackground = SKColor.Parse("#26383C"),
        PressedBackground = Obsidian, DisabledBackground = Obsidian,
        Border = Border, FocusBorder = Cyan, CornerRadius = 5,
        Font = new() { Family = Family, Foreground = Foreground, SuggestedFontSize = 14 },
        Padding = new SizeF(12, 5)
    };
    internal static Color ToColor(SKColor c) => Color.FromArgb(c.Alpha, c.Red, c.Green, c.Blue);
}
