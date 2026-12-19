using CrystalImageLab.Operations;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using SkiaSharp;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class CrossWavePresentationTests
{
    [Fact]
    public void LinkPrevalidatesBothAndWithdrawsSubscriptions()
    {
        var x = new Parameter<int>("x", new("X", "", 1, range: new(0, 10)));
        var y = new Parameter<int>("y", new("Y", "", 2, range: new(0, 5)));
        using var link = new LinkedParameterPair("Pair", x, y);
        link.SetLinked(true);
        Assert.Equal(1, y.Value);
        Assert.Throws<ArgumentException>(() => link.Set(7));
        Assert.Equal(1, x.Value); Assert.Equal(1, y.Value);
        link.Set(4);
        Assert.Equal(4, x.Value); Assert.Equal(4, y.Value);
        y.Value = 3;
        Assert.Equal(3, x.Value);
        link.SetLinked(false);
        x.Value = 9; y.Value = 2;
        Assert.Throws<ArgumentException>(() => link.SetLinked(true));
        Assert.False(link.IsLinked); Assert.Equal(2, y.Value);
        x.Value = 5; link.SetLinked(true);
        Assert.Equal(5, y.Value);
        x.Value = 8; // cannot synchronize to Y; unlink, do not mutate the notifying X.
        Assert.False(link.IsLinked); Assert.Equal(8, x.Value); Assert.Equal(5, y.Value);
        x.Value = 2; link.SetLinked(true);
        link.Dispose();
        y.Value = 1;
        Assert.Equal(2, x.Value);
    }

    [Fact]
    public void ExternalSetterNormalizationThatDisagreesUnlinks()
    {
        int external = 1;
        var x = new Parameter<int>("x", new("X", "", 1));
        var y = new Parameter<int>("y", new("Y", "", 1), () => external, v => external = Math.Min(v, 2));
        using var link = new LinkedParameterPair("Pair", x, y);
        link.SetLinked(true);
        Assert.Throws<InvalidOperationException>(() => link.Set(4));
        Assert.False(link.IsLinked);
        Assert.Equal(4, x.Value); Assert.Equal(2, y.Value);
    }

    [Fact]
    public void InspectorLinksPreviewAndWithdrawsOnSelectionChange()
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        var inspector = panel.Inspector;
        var op = inspector.Operations.OfType<CrossWaveOperation>().Single();
        inspector.Select(op);
        var preview = inspector.CurrentPreview!;
        Assert.NotNull(preview);
        Assert.True(inspector.IsLinked("amplitude-x"));
        Assert.True(inspector.IsLinked("period-x"));
        Assert.Equal(6, inspector.VisibleParameterCount);
        inspector.EditText("amplitude-x", "-0.3");
        Assert.Equal(-.3, op.AmplitudeX.Value);
        Assert.Equal(-.3, op.AmplitudeY.Value);
        Assert.Equal(-.3, preview.Mapping.AmplitudeY);
        int before = preview.Revision;
        inspector.EditText("amplitude-x", "NaN");
        Assert.NotNull(inspector.ValidationError);
        Assert.Equal(before, preview.Revision);
        inspector.ToggleLink("amplitude-x");
        Assert.Null(inspector.ValidationError);
        Assert.Equal(7, inspector.VisibleParameterCount);
        inspector.EditText("amplitude-y", ".1");
        Assert.Equal(-.3, op.AmplitudeX.Value);
        Assert.Equal(.1, op.AmplitudeY.Value);
        Assert.Equal(.1, preview.Mapping.AmplitudeY);
        inspector.ToggleLink("amplitude-x");
        Assert.Equal(-.3, op.AmplitudeY.Value);
        inspector.EditText("period-x", "0");
        Assert.NotNull(inspector.ValidationError);
        inspector.Reset();
        Assert.Null(inspector.ValidationError);
        Assert.Equal(.05, op.AmplitudeX.Value); Assert.Equal(.05, op.AmplitudeY.Value);
        op.PeriodY.Value = 2; // external change refreshes the linked editor
        Assert.Equal(2, op.PeriodX.Value);
        Assert.Equal("2", inspector.EditorText("period-x"));
        inspector.ToggleLink("period-x");
        inspector.EditText("period-y", ".5");
        Assert.Equal(2, op.PeriodX.Value);
        Assert.Equal(.5, preview.Mapping.PeriodY);
        inspector.ToggleLink("amplitude-x");
        foreach (var (w, h) in new[] { (1000, 720), (320, 600), (600, 120), (80, 40), (1000, 720) })
        {
            var plan = Assert.Single(panel.Host.Layout.Suggest((w, h)));
            panel.Host.Layout.Arrange(plan, (0, 0));
            using var bitmap = new SKBitmap(w, h);
            using var canvas = new SKCanvas(bitmap);
            panel.Host.OnDraw(canvas);
        }
        before = preview.Revision;
        inspector.Select(inspector.Operations[0]);
        Assert.Null(inspector.CurrentPreview);
        op.PhaseX.Value = .25;
        Assert.Equal(before, preview.Revision);
        inspector.Select(op);
        Assert.NotSame(preview, inspector.CurrentPreview);
        Assert.Equal(.25, inspector.CurrentPreview!.Mapping.PhaseX);
        panel.Dispose();
        op.PhaseY.Value = .4; // no callbacks into retired UI
    }

    [Fact]
    public void CrossWaveBackgroundSnapshotExportAndCloseNegotiation()
    {
        string directory = Path.Combine(Path.GetTempPath(), "CrossWave-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var source = new FEisel(9, 6);
            source.Fill((x, y) => new rgba_f(x / 10f, y / 10f, .4f, .5f));
            string file = Path.Combine(directory, "source.png");
            WorkingImage.SavePng(source, file);
            int posted = 0;
            using var panel = new ImagePanel(new CrystalPanelServices { RequestClose = () => posted++ }, null, 3);
            Assert.True(panel.OpenPath(file));
            var doc = panel.SelectedDocument!;
            var inspector = panel.Inspector;
            var op = inspector.Operations.OfType<CrossWaveOperation>().Single();
            inspector.Select(op);
            var expected = op.Capture().Apply(doc.Image);
            var before = doc.Image.m.Cast<rgba_f>().ToArray();
            Assert.True(panel.ApplySelectedOperation());
            Assert.IsType<CrystalCatalystLibrary.net.CustomCrystalCursor>(panel.Host.Cursor);
            inspector.EditText("amplitude-x", "0.4");
            Assert.Equal(.4, inspector.CurrentPreview!.Mapping.AmplitudeX);
            Complete();
            Assert.Null(panel.Host.Cursor);
            Assert.Equal(expected.m.Cast<rgba_f>(), panel.SelectedDocument!.Image.m.Cast<rgba_f>());
            Assert.Equal(before, doc.Image.m.Cast<rgba_f>());
            Assert.True(panel.ExportSelected(Path.Combine(directory, "result.png")));
            Assert.True(panel.ApplySelectedOperation());
            Assert.False(panel.OnCloseRequested());
            panel.ConfirmClose();
            Assert.False(panel.OnCloseRequested());
            Complete();
            Assert.Equal(1, posted);
            Assert.True(panel.OnCloseRequested());
            void Complete() => Assert.True(SpinWait.SpinUntil(() => { panel.AfterIdle(); return !panel.IsProcessing; }, TimeSpan.FromSeconds(10)));
        }
        finally { Directory.Delete(directory, true); }
    }
}
