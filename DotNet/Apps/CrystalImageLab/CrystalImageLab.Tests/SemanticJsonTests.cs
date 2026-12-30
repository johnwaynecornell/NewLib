using CrystalImageLab.Operations;
using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using JWCEssentials.net;
using NewLib;
using SkiaSharp;
using System.Text.Json.Nodes;
using Xunit;

namespace CrystalImageLab.Tests;

public sealed class SemanticJsonTests
{
    private const string Svg="<svg viewBox='0 0 100 100'><path d='M10 10 L90 10 L50 90 Z'/></svg>";
    private static TypesetOperation PathArt(ImagePanel panel)=>panel.Inspector.Operations.OfType<TypesetOperation>().Single();
    private static void Configure(TypesetOperation op,PathGeometrySource source)
    {
        op.Source.Value=source;op.Text.Value="雪\nA";op.Family.Value="serif";
        op.SvgSource.Value=Svg;op.SvgSize.Value=.55;op.Interpretation.Value=PathInterpretation.Centerline;
        op.TypographyPaletteScale.Value=2.75;op.SvgPaletteScale.Value=.61;
        op.Size.Value=24;op.Rotation.Value=15;op.X.Value=.38;op.Y.Value=.62;op.Opacity.Value=.73;op.GeometricDetail.Value=1.25;
        op.Treatment.Value=new([new(-9,new(2.123456789,-.3,.7,0)),new(null,new(.4,.5,.6,.55)),new(4,new(.1,0,.2,1))],-10,5,PaletteBoundary.Transparent);
    }

    [Theory]
    [InlineData(0,false)]
    [InlineData(0,true)]
    [InlineData(1,false)]
    [InlineData(1,true)]
    public void CompletePathArtRestoresBothSourcesAndExactArtwork(int sourceIndex,bool conventional)
    {
        using var panel=new ImagePanel(new CrystalPanelServices(),null);
        var source=(PathGeometrySource)sourceIndex;var op=PathArt(panel);Configure(op,source);panel.Inspector.Select(op);
        string json=panel.CaptureJson(false);
        string expanded=OperationPresetJson.Capture(op);
        Assert.Equal(JsonFormatting.Compact(expanded),json);
        Assert.Contains("\"domain\": { \"minimum\": -10, \"maximum\": 5 }",json);
        Assert.Contains("{ \"position\": null, \"color\": [0.4, 0.5, 0.6, 0.55] }",json);
        var image=new FEisel(110,85);
        var expected=op.Capture().Apply(image);
        op.Text.Value="Other";op.Source.Value=source==PathGeometrySource.Svg?PathGeometrySource.Typography:PathGeometrySource.Svg;
        op.SvgPaletteScale.Value=12;op.TypographyPaletteScale.Value=17;op.Opacity.Value=.1;
        panel.Inspector.EditText("size","-");
        Assert.True(panel.RestoreJson(false,conventional?expanded:json,"Loaded"));
        Assert.Equal(json,panel.CaptureJson(false));
        Assert.Null(panel.Inspector.ValidationError);
        Assert.Equal(source,op.Source.Value);Assert.Equal(Svg,op.SvgSource.Value);
        Assert.Equal("雪\nA",op.Text.Value);Assert.Null(op.Treatment.Value.Stops[1].Position);
        var actual=op.Capture().Apply(image);
        for(int y=0;y<image.Height;y++)for(int x=0;x<image.Width;x++)Assert.Equal(expected.m[y,x],actual.m[y,x]);
        Assert.Empty(panel.Documents);
    }

    [Fact]
    public void InvalidPresetDoesNotModifyAnyValueOrSelection()
    {
        using var panel=new ImagePanel(new CrystalPanelServices(),null);
        var op=PathArt(panel);Configure(op,PathGeometrySource.Svg);
        string original=OperationPresetJson.Capture(op);
        var bad=JsonNode.Parse(original)!;bad["parameters"]!["x"]=.8;bad["parameters"]!["opacity"]=2;
        var selected=panel.Inspector.Selected;
        Assert.False(panel.RestoreJson(false,bad.ToJsonString(),"Loaded"));
        Assert.Equal(original,OperationPresetJson.Capture(op));Assert.Same(selected,panel.Inspector.Selected);
        bad=JsonNode.Parse(original)!;bad["parameters"]!["svg-source"]="<invalid>";
        Assert.False(panel.RestoreJson(false,bad.ToJsonString(),"Loaded"));
        Assert.False(panel.RestoreJson(false,PaletteJson.Capture(op.Treatment.Value),"Loaded"));
        Assert.Equal(original,OperationPresetJson.Capture(op));
    }

    [Fact]
    public void IndependentPairsAndResizeValidationRestoreCompleteValues()
    {
        using var panel=new ImagePanel(new CrystalPanelServices(),null);
        var wave=new CrossWaveOperation();wave.AmplitudeX.Value=.2;wave.AmplitudeY.Value=.7;
        Assert.True(panel.RestoreJson(false,OperationPresetJson.Capture(wave),"Loaded"));
        var selected=Assert.IsType<CrossWaveOperation>(panel.Inspector.Selected);
        Assert.Equal(.2,selected.AmplitudeX.Value);Assert.Equal(.7,selected.AmplitudeY.Value);
        Assert.False(panel.Inspector.IsLinked("amplitude-x"));
        var resize=new ResizeOperation();resize.Width.Value=123;resize.Height.Value=67;resize.BorderColor.Value=new(2,-.4f,.3f,.7f);
        string json=OperationPresetJson.Capture(resize);
        Assert.True(panel.RestoreJson(false,json,"Loaded"));
        Assert.Equal(JsonFormatting.Compact(json),panel.CaptureJson(false));Assert.False(panel.Inspector.Aspect.IsLinked);
        Assert.Contains("\"border-color\": [2, -0.4, 0.3, 0.7]",panel.CaptureJson(false));
        var invalid=JsonNode.Parse(json)!;invalid["parameters"]!["width"]=32768;invalid["parameters"]!["height"]=32768;
        Assert.False(panel.RestoreJson(false,invalid.ToJsonString(),"Loaded"));
        Assert.Equal(JsonFormatting.Compact(json),panel.CaptureJson(false));
        Assert.Throws<InvalidOperationException>(()=>OperationPresetJson.Capture(new InterpolateOperation()));
    }

    [Fact]
    public void ImageLabDefaultTextContextReachesFilePopupAndWithdrawsWithIt()
    {
        string? clipboard = null;
        using var panel = new ImagePanel(new CrystalPanelServices
        {
            ReadClipboard = () => clipboard,
            WriteClipboard = value => clipboard = value
        }, null);
        using var overlay = new CrystalContextualPopup();
        var surface = new System.Drawing.RectangleF(0, 0, 480, 600);
        var standard = panel.Host.ContextFallbackProvider;
        Assert.NotNull(standard);
        CrystalTextEditor? invoked = null;
        panel.Host.ContextFallbackProvider = (target, point) =>
        {
            invoked = Assert.IsType<CrystalTextEditor>(target);
            Assert.Null(invoked.ContextMenuProvider);
            return standard!(target, point);
        };
        Draw();panel.Host.SetFocus(true);
        var input = Assert.IsType<CrystalContextRequest>(panel.Host.GetContextRequest(new System.Drawing.PointF(20,60)));
        Assert.True(overlay.Show(input, surface));
        Assert.NotNull(invoked);
        var mainPath = invoked;
        overlay.Close();

        panel.Inspector.Select(PathArt(panel));
        panel.ShowJsonActions(true);Draw();
        panel.JsonPopup.KeyDown(KeyCode.Home,false,false);
        for(int i=0;i<6;i++)panel.JsonPopup.KeyDown(KeyCode.Down,false,false); // Load JSON
        panel.JsonPopup.KeyDown(KeyCode.Space,false,false);
        Draw();
        panel.JsonPopup.TextInput("palette.json");
        var request = Assert.IsType<CrystalContextRequest>(panel.Host.GetContextRequest(new System.Drawing.PointF(60,270)));
        Assert.NotSame(mainPath,invoked);
        Assert.Equal("palette.json",invoked!.Text);
        invoked.SelectAll();
        Assert.True(overlay.Show(request,surface));
        Assert.True(invoked.IsFocused);
        overlay.KeyDown(KeyCode.Down,false,false);
        overlay.KeyDown(KeyCode.Enter,false,false); // Copy
        Assert.Equal("palette.json",clipboard);
        Assert.False(overlay.IsVisible);
        request = Assert.IsType<CrystalContextRequest>(panel.Host.GetContextRequest(null));
        Assert.True(overlay.Show(request,surface));
        panel.JsonPopup.Cancel();
        Assert.False(overlay.Refresh());

        void Draw()
        {
            var plan=Assert.Single(panel.Host.Layout.Suggest((surface.Width,surface.Height)));
            panel.Host.Layout.Arrange(plan,(0,0));
            using var bmp=new SKBitmap(480,600);using var canvas=new SKCanvas(bmp);panel.Host.OnDraw(canvas);
        }
    }

    [Fact]
    public void ContextualPaletteUsesSameValidatedInterchangeAndLiveFormatAvailability()
    {
        string? clipboard = null;
        IReadOnlyList<string> formats = ["text/plain"];
        using var panel = new ImagePanel(new CrystalPanelServices
        {
            ReadClipboard = () => clipboard,
            WriteClipboard = value => clipboard = value,
            ClipboardFormats = () => formats
        }, null);
        using var popup = new CrystalContextualPopup();
        var op = PathArt(panel);
        Configure(op, PathGeometrySource.Svg);
        panel.Inspector.Select(op);
        string expected = panel.CaptureJson(true);
        panel.Inspector.SelectTypesetPage(PathArtPage.Treatment);
        var bounds = new System.Drawing.RectangleF(0, 0, 1120, 760);
        void Open()
        {
            var plan = Assert.Single(panel.Host.Layout.Suggest((bounds.Width, bounds.Height)));
            panel.Host.Layout.Arrange(plan, (0, 0));
            panel.Host.SetFocus(true);
            var inspector = panel.Inspector.Host.Bounds;
            var editor = panel.Inspector.TreatmentEditor.Host.Bounds;
            // Actual nested, hit-tested palette strip, not a direct provider invocation.
            var point = new System.Drawing.PointF(inspector.X + editor.X + 10, inspector.Y + editor.Y + 5);
            var request = Assert.IsType<CrystalContextRequest>(panel.Host.GetContextRequest(point));
            Assert.True(popup.Show(request, bounds));
        }
        void Down(int count)
        {
            for (int i = 0; i < count; i++) popup.KeyDown(KeyCode.Down, false, false);
        }
        void Enter() => popup.KeyDown(KeyCode.Enter, false, false);

        Open();
        Down(3); Enter(); // Browse, Load, Save, Copy
        Assert.Equal(expected, clipboard);
        op.Treatment.Value = TypesetOperation.Preset(3);
        Open();
        Down(4); Enter();
        Assert.Equal(expected, panel.CaptureJson(true));

        clipboard = "not JSON";
        Open();
        Down(4); Enter();
        Assert.Equal(expected, panel.CaptureJson(true));

        // The compatible representation disappears after construction. Activation is rechecked.
        clipboard = PaletteJson.Capture(TypesetOperation.Preset(0));
        Open();
        Down(4);
        formats = ["image/png"];
        Enter();
        Assert.True(popup.IsVisible);
        Assert.Equal(expected, panel.CaptureJson(true));
        popup.Close();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PopupUsesConsumerOwnedTypedClipboardPolicy(bool treatment)
    {
        string? clipboard=null;
        var requested=new List<CrystalClipboardTextFormat>();
        using var panel=new ImagePanel(new CrystalPanelServices
        {
            GetClipboardText=format=>
            {
                requested.Add(format);
                return new BoundVar<string?>(()=>clipboard,value=>clipboard=value);
            },
            ReadClipboard=()=>throw new InvalidOperationException("Unexpected untyped fallback"),
            WriteClipboard=_=>throw new InvalidOperationException("Unexpected untyped fallback")
        },null);
        var op=PathArt(panel);Configure(op,PathGeometrySource.Svg);panel.Inspector.Select(op);
        string expected=panel.CaptureJson(treatment);
        Choose(treatment?8:2);
        Assert.Equal(expected,clipboard);
        op.Treatment.Value=TypesetOperation.Preset(3);
        if(!treatment){op.Text.Value="Changed";op.Source.Value=PathGeometrySource.Typography;}
        Choose(treatment?9:3);
        Assert.Equal(expected,panel.CaptureJson(treatment));
        Assert.Equal(2,requested.Count);
        Assert.Same(requested[0],requested[1]);
        Assert.Equal(treatment?"application/vnd.newage.palette+json":"application/vnd.newage.operation-preset+json",requested[0].Name);
        Assert.Equal(new[]{"application/json","text/plain"},requested[0].ReadFallbacks);
        Assert.Equal(new[]{"application/json","text/plain"},requested[0].OfferAliases);

        void Choose(int index)
        {
            panel.ShowJsonActions(treatment);
            var plan=Assert.Single(panel.Host.Layout.Suggest((480,600)));panel.Host.Layout.Arrange(plan,(0,0));
            using var bmp=new SKBitmap(480,600);using var canvas=new SKCanvas(bmp);panel.Host.OnDraw(canvas);
            panel.JsonPopup.KeyDown(KeyCode.Home,false,false);
            for(int i=0;i<index;i++)panel.JsonPopup.KeyDown(KeyCode.Down,false,false);
            panel.JsonPopup.KeyDown(KeyCode.Space,false,false);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PopupPlainClipboardAndFileRoundTripThroughActions(bool conventional)
    {
        string? clipboard=null;
        using var panel=new ImagePanel(new CrystalPanelServices{ReadClipboard=()=>clipboard,WriteClipboard=s=>clipboard=s},null);
        var op=PathArt(panel);Configure(op,PathGeometrySource.Svg);panel.Inspector.Select(op);
        panel.Inspector.SelectTypesetPage(PathArtPage.Treatment);
        string expected=panel.CaptureJson(true);
        string expanded=PaletteJson.Capture(op.Treatment.Value);
        Assert.Equal(JsonFormatting.Compact(expanded),expected);
        Assert.Contains("{ \"position\": null, \"color\": [0.4, 0.5, 0.6, 0.55] }",expected);
        Assert.True(PaletteJson.TryParse(expected,out var restored,out var error),error);
        Assert.Equal<PaletteStop>(op.Treatment.Value.Stops,restored!.Value.Stops);
        Choose(8);Assert.Equal(expected,clipboard);
        if(conventional)clipboard=expanded;
        op.Treatment.Value=TypesetOperation.Preset(3);
        Choose(9);Assert.Equal(expected,panel.CaptureJson(true));
        var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
        try
        {
            var file=Path.Combine(dir,"雪 palette.json");
            Choose(7);Assert.True(panel.JsonPopup.Visible);Draw();
            panel.JsonPopup.TextInput(file);panel.JsonPopup.KeyDown(KeyCode.Enter,false,false);
            Assert.Equal(expected,SemanticJsonFile.Read(file));
            op.Treatment.Value=TypesetOperation.Preset(0);
            var loadFile=file;
            if(conventional)
            {
                loadFile=Path.Combine(dir,"conventional.json");
                SemanticJsonFile.Save(loadFile,expanded);
            }
            Choose(6);Draw();panel.JsonPopup.TextInput(loadFile);panel.JsonPopup.KeyDown(KeyCode.Enter,false,false);
            Assert.Equal(expected,panel.CaptureJson(true));
            Assert.Throws<IOException>(()=>SemanticJsonFile.Save(file,"replacement"));
            Assert.Equal(expected,SemanticJsonFile.Read(file));Assert.Equal(conventional?2:1,Directory.GetFiles(dir).Length);
            panel.ShowJsonActions(true);Draw();panel.JsonPopup.KeyDown(KeyCode.Escape,false,false);
            Assert.False(panel.JsonPopup.Visible);
        }
        finally{Directory.Delete(dir,true);}

        void Choose(int index)
        {
            panel.ShowJsonActions(true);Draw();
            panel.JsonPopup.KeyDown(KeyCode.Home,false,false);
            for(int i=0;i<index;i++)panel.JsonPopup.KeyDown(KeyCode.Down,false,false);
            panel.JsonPopup.KeyDown(KeyCode.Space,false,false);
        }
        void Draw()
        {
            var plan=Assert.Single(panel.Host.Layout.Suggest((480,600)));panel.Host.Layout.Arrange(plan,(0,0));
            using var bmp=new SKBitmap(480,600);using var canvas=new SKCanvas(bmp);panel.Host.OnDraw(canvas);
        }
    }

    [Theory]
    [InlineData(4, PrismaticAura)]
    [InlineData(5, CelestialPlasma)]
    public void AuthoredPalettePresetsPreserveSemanticsAndExchangeEditedValues(int index, string authoredJson)
    {
        string? clipboard=null;
        using var panel=new ImagePanel(new CrystalPanelServices
            {ReadClipboard=()=>clipboard,WriteClipboard=value=>clipboard=value},null);
        var op=PathArt(panel);Configure(op,PathGeometrySource.Svg);panel.Inspector.Select(op);
        panel.Inspector.SelectTypesetPage(PathArtPage.Treatment);
        Assert.True(PaletteJson.TryParse(authoredJson,out var authored,out var error),error);

        Choose(index);Assert.False(panel.JsonPopup.Visible);
        Assert.Equal(PaletteJson.Capture(authored!.Value),PaletteJson.Capture(op.Treatment.Value));
        Assert.Equal(.61,op.SvgPaletteScale.Value);Assert.Equal(2.75,op.TypographyPaletteScale.Value);
        Assert.Equal(PathGeometrySource.Svg,op.Source.Value);
        var original=panel.CaptureJson(true);
        var editor=panel.Inspector.TreatmentEditor;
        editor.Select(3);editor.ChangeColor(new(1.23456789,.25,.75,.5));
        Assert.Equal(new rgba_d(1.23456789,.25,.75,.5),op.Treatment.Value.Stops[3].Color);
        var edited=panel.CaptureJson(true);Assert.NotEqual(original,edited);
        Choose(8);Assert.Equal(edited,clipboard);
        Choose(index);Assert.Equal(original,panel.CaptureJson(true));
        Choose(9);Assert.Equal(edited,panel.CaptureJson(true));

        var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
        try
        {
            var file=Path.Combine(dir,"authored palette.json");
            Choose(7);Draw();panel.JsonPopup.TextInput(file);panel.JsonPopup.KeyDown(KeyCode.Enter,false,false);
            Assert.Equal(edited,SemanticJsonFile.Read(file));
            Choose(index);Assert.Equal(original,panel.CaptureJson(true));
            Choose(6);Draw();panel.JsonPopup.TextInput(file);panel.JsonPopup.KeyDown(KeyCode.Enter,false,false);
            Assert.Equal(edited,panel.CaptureJson(true));
            Assert.Equal(.61,op.SvgPaletteScale.Value);Assert.Equal(2.75,op.TypographyPaletteScale.Value);
        }
        finally{Directory.Delete(dir,true);}

        void Choose(int row)
        {
            panel.ShowJsonActions(true);Draw();
            panel.JsonPopup.KeyDown(KeyCode.Home,false,false);
            for(int i=0;i<row;i++)panel.JsonPopup.KeyDown(KeyCode.Down,false,false);
            panel.JsonPopup.KeyDown(KeyCode.Space,false,false);
        }
        void Draw()
        {
            var plan=Assert.Single(panel.Host.Layout.Suggest((480,600)));panel.Host.Layout.Arrange(plan,(0,0));
            using var bmp=new SKBitmap(480,600);using var canvas=new SKCanvas(bmp);panel.Host.OnDraw(canvas);
        }
    }

    private const string PrismaticAura = """
        {
          "format": "NewLib.Palette",
          "version": 1,
          "name": "Prismatic Aura",
          "value": {
            "domain": { "minimum": -64, "maximum": 8 },
            "lowerBoundary": "Transparent",
            "upperBoundary": "Hold",
            "stops": [
              { "position": -64, "color": [0.19, 0.07, 0.32, 0] },
              { "position": -54, "color": [0.39, 0.23, 0.88, 0.45] },
              { "position": -46, "color": [0.14, 0.37, 1.05, 0.85] },
              { "position": -38, "color": [0.07, 0.80, 0.92, 0.95] },
              { "position": -30, "color": [0.27, 0.86, 0.45, 1] },
              { "position": -22, "color": [0.95, 0.87, 0.28, 1] },
              { "position": -14, "color": [1.10, 0.59, 0.18, 1] },
              { "position": -7,  "color": [0.95, 0.20, 0.26, 1] },
              { "position": -2,  "color": [1.15, 0.65, 0.55, 1] },
              { "position": 0,   "color": [1.15, 1.08, 0.92, 1] },
              { "position": 2,   "color": [0.92, 0.87, 0.75, 1] },
              { "position": 8,   "color": [0.12, 0.07, 0.22, 1] }
            ]
          }
        }
        """;

    private const string CelestialPlasma = """
        {
          "format": "NewLib.Palette",
          "version": 1,
          "name": "Celestial Plasma",
          "value": {
            "domain": { "minimum": -32, "maximum": 12 },
            "lowerBoundary": "Transparent",
            "upperBoundary": "Hold",
            "stops": [
              { "position": -32, "color": [0.06, 0.12, 0.27, 0] },
              { "position": -26, "color": [0.08, 0.24, 0.52, 0.14] },
              { "position": -20, "color": [0.32, 0.23, 0.76, 0.38] },
              { "position": -14, "color": [0.68, 0.19, 0.81, 0.65] },
              { "position": -9, "color": [1, 0.38, 0.49, 0.85] },
              { "position": -5, "color": [1.3, 0.73, 0.36, 0.95] },
              { "position": -2, "color": [1.45, 1.2, 0.81, 1] },
              { "position": 0, "color": [1.3, 1.35, 1.4, 1] },
              { "position": 1.5, "color": [0.33, 0.85, 1.2, 0.95] },
              { "position": 4, "color": [0.44, 0.27, 0.87, 0.72] },
              { "position": 8, "color": [0.16, 0.08, 0.29, 0.25] },
              { "position": 12, "color": [0.06, 0.05, 0.16, 0] }
            ]
          }
        }
        """;
}
