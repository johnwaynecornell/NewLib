using System.Drawing;
using CrystalCatalystLibrary.net;
using CrystalImageLab.Operations;
using CrystalSkia.net;
using NewLib;
using SkiaSharp;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class FilePickerIntegrationTests
{
    [Fact]
    public void MultipleImportPublishesSuccessfulImagesInOrderAndKeepsExistingDocuments()
    {
        string directory = Directory.CreateTempSubdirectory("imagelab-import-").FullName;
        try
        {
            using var panel = new ImagePanel(new CrystalPanelServices(), null);
            string Make(string name)
            {
                string path = Path.Combine(directory, name);
                using var bitmap = new SKBitmap(8, 6);
                using var image = SKImage.FromBitmap(bitmap);
                using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                using var stream = File.Create(path);
                data.SaveTo(stream);
                return path;
            }
            var a = Make("a.png"); var b = Make("b.png"); var c = Make("c.png");
            string bad = Path.Combine(directory, "bad.png"); File.WriteAllText(bad, "not an image");
            Assert.True(panel.OpenPath(a));
            panel.BeginImport([c, bad, b]);
            Assert.True(SpinWait.SpinUntil(() => { panel.AfterIdle(); return !panel.IsImporting; }, TimeSpan.FromSeconds(30)));
            Assert.Equal(new[] { a, c, b }, panel.Documents.Select(d => d.SourcePath));
        }
        finally { Directory.Delete(directory, true); }
    }

    [Fact]
    public void ImportOverlayForwardsModifierChoiceGestures()
    {
        string directory = Directory.CreateTempSubdirectory("imagelab-picker-modifier-").FullName;
        try
        {
            string[] files = Enumerable.Range(0, 4).Select(i => Path.Combine(directory, $"image{i}.png")).ToArray();
            foreach (string file in files) File.WriteAllText(file, "");
            using var panel = new ImagePanel(new CrystalPanelServices(), null);
            panel.BrowseImage();
            var picker = Assert.IsType<CrystalFilePicker>(panel.FilePicker.Picker);
            picker.Navigate(directory);
            Assert.True(SpinWait.SpinUntil(() => { picker.Poll(); return !picker.IsBusy; }, TimeSpan.FromSeconds(30)));
            Draw();
            Click(0);
            Assert.Empty(picker.SelectedEntries);
            Click(2, shift: true);
            Assert.Equal(files[..3], Chosen());
            Click(1, control: true);
            Assert.Equal(new[] { files[0], files[2] }, Chosen());
            Click(3, shift: true, control: true);
            Assert.Equal(files, Chosen());

            string[] Chosen() => picker.SelectedEntries.Select(e => e.Path).ToArray();
            void Draw()
            {
                var plan = Assert.Single(panel.Host.Layout.Suggest((900, 700)));
                panel.Host.Layout.Arrange(plan, (0, 0));
                using var surface = new SKBitmap(900, 700);
                using var canvas = new SKCanvas(surface);
                panel.Host.OnDraw(canvas);
            }
            void Click(int i, bool shift = false, bool control = false)
            {
                Draw();
                var bounds = picker.Contents.ItemBounds(picker.Contents.Source.Items[^(4-i)]);
                var origin = picker.Bounds.Location;
                var split = picker.Splitter.Bounds.Location;
                var list = picker.Contents.Bounds.Location;
                // Popup child bounds are expressed in the overlay's containing
                // surface. Route through the actual application host, not the list.
                var point = new PointF(origin.X + split.X + list.X + bounds.Left + 40,
                    origin.Y + split.Y + list.Y + bounds.Top + 10);
                panel.Host.PointerDown(point, CrystalMouseButton.Left, shift, control);
                panel.Host.PointerUp(point, CrystalMouseButton.Left);
            }
        }
        finally { Directory.Delete(directory, true); }
    }

    [Fact]
    public void CancelImportDiscardsPendingDecodesWithoutPublishingTabs()
    {
        string directory = Directory.CreateTempSubdirectory("imagelab-import-cancel-").FullName;
        try
        {
            using var panel = new ImagePanel(new CrystalPanelServices(), null);
            string path = Path.Combine(directory, "image.png");
            using (var bitmap = new SKBitmap(8, 6))
            using (var image = SKImage.FromBitmap(bitmap))
            using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
            using (var stream = File.Create(path)) data.SaveTo(stream);
            panel.BeginImport([path, path]);
            // Completion is published by AfterIdle, so cancellation is deterministic
            // without requiring an interruptible decoder or a timing-sensitive delay.
            panel.BrowseImage();
            Assert.True(SpinWait.SpinUntil(() => { panel.AfterIdle(); return !panel.IsImporting; }, TimeSpan.FromSeconds(30)));
            Assert.Empty(panel.Documents);
        }
        finally { Directory.Delete(directory, true); }
    }

    [Fact]
    public void BrowseFeedsExistingImportExportAndJsonPolicies()
    {
        string directory = Directory.CreateTempSubdirectory("imagelab-picker-").FullName;
        try
        {
            using var panel = new ImagePanel(new CrystalPanelServices(),null);
            string input = Path.Combine(directory,"雪 image.png");
            using(var bitmap = new SKBitmap(12,10))
            using(var image = SKImage.FromBitmap(bitmap))
            using(var data = image.Encode(SKEncodedImageFormat.Png,100))
            using(var stream = File.Create(input)) data.SaveTo(stream);
            panel.BrowseImage();
            var importPicker = Prepare(input);
            importPicker.CommitFilename();
            Wait(() => !importPicker.IsBusy);
            Assert.Single(importPicker.SelectedEntries);
            importPicker.Accept();
            Wait(() => !panel.FilePicker.Visible);
            Wait(() => { panel.AfterIdle(); return !panel.IsImporting; });
            Assert.Single(panel.Documents);
            string output = Path.Combine(directory,"result.png");
            panel.BrowseExport();
            Select(output);
            Assert.True(File.Exists(output));
            byte[] original = File.ReadAllBytes(output);
            panel.BrowseExport();
            var existing = Prepare(output);
            existing.Accept();
            Wait(() => !existing.IsBusy);
            Assert.True(panel.FilePicker.Visible);
            Assert.Equal(original,File.ReadAllBytes(output));
            panel.FilePicker.Cancel();

            var op=panel.Inspector.Operations.OfType<TypesetOperation>().Single();
            panel.Inspector.Select(op);
            var svg = Path.Combine(directory,"shape.svg");
            File.WriteAllText(svg,"<svg viewBox='0 0 10 10'><circle cx='5' cy='5' r='4'/></svg>");
            panel.Inspector.BrowseSvg(); Select(svg);
            Assert.Contains("<circle",op.SvgSource.Value);
            string acceptedSvg = op.SvgSource.Value;
            var badSvg = Path.Combine(directory,"bad.svg"); File.WriteAllText(badSvg,"<invalid>");
            panel.Inspector.BrowseSvg(); Select(badSvg);
            Assert.Equal(acceptedSvg,op.SvgSource.Value);
            var palette=Path.Combine(directory,"palette.json");
            string expected=panel.CaptureJson(true);
            panel.JsonPopup.ShowFile("Save palette","Save",path=>SemanticJsonFile.Save(path,panel.CaptureJson(true)));
            panel.JsonPopup.BrowseFile(); Select(palette);
            Assert.Equal(expected,SemanticJsonFile.Read(palette));
            op.Treatment.Value=TypesetOperation.Preset(2);
            panel.JsonPopup.ShowFile("Load palette","Load",path=>panel.RestoreJson(true,SemanticJsonFile.Read(path),"Loaded"));
            panel.JsonPopup.BrowseFile(); Select(palette);
            Assert.Equal(expected,panel.CaptureJson(true));

            CrystalFilePicker Prepare(string path)
            {
                var picker=Assert.IsType<CrystalFilePicker>(panel.FilePicker.Picker);
                var plan=Assert.Single(panel.Host.Layout.Suggest((900,700)));panel.Host.Layout.Arrange(plan,(0,0));
                using(var surface=new SKBitmap(900,700)) using(var canvas=new SKCanvas(surface)) panel.Host.OnDraw(canvas);
                picker.Navigate(directory);
                Wait(()=>!picker.IsBusy);
                picker.Filename=path;
                return picker;
            }
            void Select(string path)
            {
                var picker=Prepare(path);picker.Accept();
                Wait(()=>!panel.FilePicker.Visible);
            }
            void Wait(Func<bool> condition) => Assert.True(SpinWait.SpinUntil(()=>
            {
                panel.FilePicker.Picker?.Poll();return condition();
            },TimeSpan.FromSeconds(10)));
        }
        finally { Directory.Delete(directory,true); }
    }
}
