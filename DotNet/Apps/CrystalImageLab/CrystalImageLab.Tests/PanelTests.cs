using CrystalLayout;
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
}
