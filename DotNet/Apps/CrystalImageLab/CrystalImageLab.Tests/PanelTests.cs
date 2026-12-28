using CrystalLayout;
using CrystalImageLab.Operations;
using CrystalSkia.net;
using SkiaSharp;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class PanelTests
{
    [Fact]
    public void PanelNegotiatesAndDrawsAcrossResizeSizes()
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        foreach (var (w, h) in new[] { (1000, 720), (320, 600), (600, 120), (80, 40), (1000, 720) })
        {
            var plan = Assert.Single(panel.Host.Layout.Suggest((w, h)));
            Assert.Equal(w, plan.Size.Width);
            Assert.Equal(h, plan.Size.Height);
            panel.Host.Layout.Arrange(plan, (0, 0));
            using var bitmap = new SKBitmap(w, h);
            using var canvas = new SKCanvas(bitmap);
            panel.Host.OnDraw(canvas);
        }
    }

    [Fact]
    public void MaximizedInspectorUsesCompactRowsAndRestoresNarrowPresentation()
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        var inspector = panel.Inspector;
        var resize = inspector.Operations.OfType<ResizeOperation>().Single();
        var wave = inspector.Operations.OfType<CrossWaveOperation>().Single();

        Arrange(1920, 1080);
        Assert.InRange(inspector.Host.Bounds.Height, 1, 80 + 2 * inspector.Host.Padding.Height); // Parameterless operation.
        inspector.Select(resize);
        Arrange(1920, 1080);
        Assert.InRange(inspector.Host.Bounds.Height, 180, 224);
        CheckResizePlacement(1920, true);

        Arrange(320, 600);
        CheckResizePlacement(320, false);
        Arrange(1100, 800);
        CheckResizePlacement(1100, true);

        inspector.Select(wave);
        inspector.ToggleLink("amplitude-x");
        inspector.ToggleLink("period-x");
        Assert.Equal(8, inspector.VisibleParameterCount);
        Arrange(1920, 1080);
        Assert.InRange(inspector.Host.Bounds.Height, 150, 196);
        Assert.Equal(8, inspector.VisibleParameterCount);
        Arrange(320, 600);
        Arrange(1920, 1080);
        inspector.Select(inspector.Operations[0]);
        Arrange(1920, 1080);
        Assert.InRange(inspector.Host.Bounds.Height, 1, 80 + 2 * inspector.Host.Padding.Height);

        void CheckResizePlacement(int width, bool sideBySide)
        {
            var plan = Assert.Single(inspector.Host.Layout.Suggest((width, inspector.Host.Bounds.Height)));
            var slots = Assert.Single(plan.Children).Proposition.Children;
            var color = Assert.Single(slots, s => ReferenceEquals(s.Proposition.Participant, inspector.ColorEditor.Host.Layout));
            var preview = Assert.Single(slots, s => ReferenceEquals(s.Proposition.Participant, inspector.CurrentResizePreview!.Layout));
            if (sideBySide)
                Assert.True(preview.Offset.X >= color.Offset.X + color.Proposition.Size.Width);
            else
                Assert.True(preview.Offset.Y >= color.Offset.Y + color.Proposition.Size.Height);
        }

        void Arrange(int w, int h)
        {
            var plan = Assert.Single(panel.Host.Layout.Suggest((w, h)));
            panel.Host.Layout.Arrange(plan, (0, 0));
            using var bitmap = new SKBitmap(w, h);
            using var canvas = new SKCanvas(bitmap);
            panel.Host.OnDraw(canvas);
        }
    }
}
