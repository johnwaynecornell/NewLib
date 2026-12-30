using CrystalImageLab.Operations;
using CrystalSkia.net;
using CrystalCatalystLibrary.net;
using NewLib;
using NewLib_Skia;
using SkiaSharp;
using Xunit;

namespace CrystalImageLab.Tests;

public class PathArtTests
{
    private const string Square="<svg viewBox='0 0 100 100'><rect x='25' y='25' width='50' height='50'/></svg>";
    private static PaletteDefinition Bands => new([new(-10,new(1,0,0,0)),new(-5,new(1,0,0,1)),new(0,new(0,1,0,1)),new(5,new(0,0,1,1))],-10,5,PaletteBoundary.Transparent,PaletteBoundary.Hold);
    private static TypesetSettings Settings(TypesetOperation op,PathInterpretation interpretation=PathInterpretation.Silhouette)
        =>op.Settings with{Svg=new(Square,1,interpretation,0,TextAnchor.Center),Palette=Bands};

    [Fact]
    public void EverySpecimenParsesAndHasGeometry()
    {
        foreach(var specimen in SvgSpecimens.All)
        {
            using var g=SvgPathGeometry.Parse(specimen.Markup);
            Assert.False(g.Elements.Count==0,specimen.Name);
        }
    }

    [Fact]
    public void InterpretationChangesSignButNotAcquiredGeometry()
    {
        using var op=new TypesetOperation();using var cache=new TypographyFieldCache();
        var src=new FEisel(100,100);
        var settings=Settings(op);
        var silhouette=cache.Render(src,settings,false);
        Assert.Equal(1,silhouette.m[50,50].b);
        var line=cache.Render(src,settings with{Svg=settings.Svg! with{Interpretation=PathInterpretation.Centerline}},false);
        Assert.Equal(0,line.m[50,50].a);
        Assert.Equal((double)line.m[50,20].r,(double)line.m[50,30].r,5);
        Assert.Equal((double)line.m[50,20].a,(double)line.m[50,30].a,5);
        Assert.Equal(1,cache.GeometryBuilds);Assert.Equal(1,cache.ExpansionBuilds);Assert.Equal(2,cache.FieldBuilds);
        Assert.Equal(0,cache.FillMilliseconds);
        Assert.Equal(0,src.m[50,50].a);
        Assert.NotSame(src.m,silhouette.m);
    }

    [Fact]
    public void ScaleChangesCoverageNotPaletteOrGeometry()
    {
        using var op=new TypesetOperation();using var cache=new TypographyFieldCache();
        var src=new FEisel(100,100);var settings=Settings(op);
        var identity=cache.Render(src,settings,false);
        var same=cache.Render(src,settings with{PaletteScale=1},false);
        Assert.Equal(identity.m[50,15],same.m[50,15]);
        var smaller=cache.Render(src,settings with{PaletteScale=.5},false);
        Assert.Equal(0,smaller.m[50,18].a);
        Assert.True(cache.Diagnostics!.CacheHit);
        var bigger=cache.Render(src,settings with{PaletteScale=2},false);
        Assert.True(bigger.m[50,12].a>0);
        Assert.Equal(1,cache.GeometryBuilds);Assert.Equal(1,cache.ExpansionBuilds);Assert.Equal(2,cache.FieldBuilds);
        Assert.Equal(-10,settings.Palette.Resolved.Minimum);
        Assert.Throws<ArgumentOutOfRangeException>(()=>cache.Render(src,settings with{PaletteScale=double.NaN},false));
        Assert.ThrowsAny<ArgumentException>(()=>op.SvgPaletteScale.Value=0);
        var held=new PaletteDefinition([new(-5,new(1,0,0,.5)),new(0,new(0,0,1,1))],-5,0,PaletteBoundary.Hold);
        var unbounded=cache.Render(src,settings with{Palette=held,PaletteScale=3},false);
        Assert.Equal(.5f,unbounded.m[0,0].a);
    }

    [Fact]
    public void DisconnectedOpenContoursSplitWithoutClosingAndMatchUnsplit()
    {
        using var op=new TypesetOperation();using var split=new TypographyFieldCache();using var joined=new TypographyFieldCache(false);
        var src=new FEisel(160,160);
        var settings=Settings(op,PathInterpretation.Centerline) with
        { Svg=new("<svg viewBox='0 0 100 100'><path d='M5 5 L20 5 M80 95 L95 95'/></svg>",1,PathInterpretation.Centerline,0,TextAnchor.Center),
            PaletteScale=.25 };
        var a=split.Render(src,settings,false);var b=joined.Render(src,settings,false);
        Assert.Equal(2,split.RegionCount);
        Assert.Equal(2,split.PrimitiveCount);
        for(int y=0;y<src.Height;y++)for(int x=0;x<src.Width;x++)
            Assert.Equal(a.m[y,x],b.m[y,x]);
        Assert.True(split.FieldSamples<joined.FieldSamples);
    }

    [Fact]
    public void PlacementUsesViewBoxAndPreviewScale()
    {
        var s=new SvgSettings(Square,1,PathInterpretation.Silhouette,90,TextAnchor.Center);
        using var a=TypographyFieldCache.AcquireSvg(s,400,200,1);
        using var b=TypographyFieldCache.AcquireSvg(s,400,200,.5);
        Assert.Equal(100d,(double)a.Bounds.Width,3);
        Assert.Equal(50d,(double)b.Bounds.Width,3);
        Assert.Equal(-50d,(double)a.Bounds.Left,3);
        Assert.True(a.Contains(0,0));
        using var c=TypographyFieldCache.AcquireSvg(s with{Rotation=0,Anchor=TextAnchor.TopLeft},400,200,1);
        Assert.Equal(50d,(double)c.Bounds.Left,3);
    }

    [Fact]
    public void SourceSelectionImportAndDraftsRetainIndependentSemanticValues()
    {
        using var panel=new ImagePanel(new CrystalPanelServices(),null);
        var inspector=panel.Inspector;var op=inspector.Operations.OfType<TypesetOperation>().Single();
        inspector.Select(op);op.Text.Value="Original text";op.TypographyPaletteScale.Value=2;
        var palette=op.Treatment.Value;
        inspector.SelectTypesetPage(PathArtPage.Svg);Assert.Equal(PathGeometrySource.Typography,op.Source.Value);
        Assert.True(inspector.SetSvg(Square));op.SvgPaletteScale.Value=3;
        Assert.Equal(PathGeometrySource.Svg,op.Source.Value);Assert.Equal(3,op.Settings.PaletteScale);
        inspector.ToggleMarkup();inspector.EditText("svg-source","<svg>");
        Assert.NotNull(inspector.ValidationError);Assert.Equal(Square,op.SvgSource.Value);
        inspector.ActivateSource(PathGeometrySource.Typography);Assert.Null(inspector.ValidationError);
        Assert.Equal(2,op.Settings.PaletteScale);Assert.Equal("Original text",op.Text.Value);Assert.Same(palette,op.Treatment.Value);
        inspector.ActivateSource(PathGeometrySource.Svg);Assert.NotNull(inspector.ValidationError);
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+" 雪 art.svg");
        try
        {
            File.WriteAllText(file,"<svg><script/></svg>");Assert.False(inspector.ImportSvg(file));Assert.Equal(Square,op.SvgSource.Value);
            File.WriteAllText(file,SvgSpecimens.All[2].Markup);Assert.True(inspector.ImportSvg(file));File.Delete(file);
            Assert.Equal(SvgSpecimens.All[2].Markup,op.SvgSource.Value);Assert.Null(inspector.ValidationError);
        }
        finally{File.Delete(file);}
        foreach(var size in new[]{(480f,600f),(1100f,800f)})
        {
            var plan=Assert.Single(panel.Host.Layout.Suggest(size));panel.Host.Layout.Arrange(plan,(0,0));
            using var bitmap=new SKBitmap((int)size.Item1,(int)size.Item2);using var canvas=new SKCanvas(bitmap);
            panel.Host.OnDraw(canvas);
        }
    }

    [Theory]
    [InlineData(380)]
    [InlineData(1100)]
    public void FramedPathArtStripNavigatesInSourceFirstOrder(int width)
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        var inspector = panel.Inspector;
        var operation = inspector.Operations.OfType<TypesetOperation>().Single();
        inspector.Select(operation);
        var host = inspector.Host;
        Assert.Equal(Ion.Border, host.Border);
        Assert.True(host.BorderThickness > 0);
        Assert.True(host.Padding.Width > 0 && host.Padding.Height > 0);

        PathArtPage[] expected = [PathArtPage.Typography, PathArtPage.Svg, PathArtPage.Placement, PathArtPage.Treatment];
        for (int i = 0; i < expected.Length; i++)
        {
            var plan = Assert.Single(host.Layout.Suggest((width, inspector.PreferredHeight(width))));
            var content = Assert.Single(plan.Children);
            Assert.Equal(host.Padding.Width, content.Offset.X);
            Assert.Equal(host.Padding.Height, content.Offset.Y);
            Assert.Equal(width - 2 * host.Padding.Width, content.Proposition.Size.Width);
            host.Layout.Arrange(plan, (0, 0));

            // The page strip follows the operation description row in the accepted plan.
            var slots = content.Proposition.Children;
            int description = Array.FindIndex(slots.ToArray(), s => s.Proposition.Presentation == "Operation description");
            Assert.True(description >= 0);
            var page = slots[description + 1 + i];
            var point = new System.Drawing.PointF(content.Offset.X + page.Offset.X + page.Proposition.Size.Width / 2,
                content.Offset.Y + page.Offset.Y + page.Proposition.Size.Height / 2);
            host.PointerDown(point, CrystalMouseButton.Left);
            host.PointerUp(point, CrystalMouseButton.Left);
            Assert.Equal(expected[i], inspector.SelectedPathArtPage);
            Assert.Equal(PathGeometrySource.Typography, operation.Source.Value);
        }
    }

    [Theory]
    [InlineData(320, 0)]
    [InlineData(1100, 1)]
    public void TreatmentStripOffersPresetsWithoutChangingSourceOrScale(int width, int sourceIndex)
    {
        using var panel = new ImagePanel(new CrystalPanelServices(), null);
        var inspector = panel.Inspector;
        var operation = inspector.Operations.OfType<TypesetOperation>().Single();
        inspector.Select(operation);
        var source = (PathGeometrySource)sourceIndex;
        inspector.ActivateSource(source);
        operation.TypographyPaletteScale.Value = 8;
        operation.SvgPaletteScale.Value = 2;
        inspector.SelectTypesetPage(PathArtPage.Treatment);

        for (int i = 0; i < 6; i++)
        {
            var host = inspector.Host;
            var plan = Assert.Single(host.Layout.Suggest((width, inspector.PreferredHeight(width))));
            var content = Assert.Single(plan.Children);
            host.Layout.Arrange(plan, (0, 0));
            var slots = content.Proposition.Children;
            int description = Array.FindIndex(slots.ToArray(), s => s.Proposition.Presentation == "Operation description");
            Assert.True(description >= 0);
            // Four page buttons, then the palette object-action button.
            var preset = slots[description + 5];
            var point = new System.Drawing.PointF(content.Offset.X + preset.Offset.X + preset.Proposition.Size.Width / 2,
                content.Offset.Y + preset.Offset.Y + preset.Proposition.Size.Height / 2);
            host.PointerDown(point, CrystalMouseButton.Left);
            host.PointerUp(point, CrystalMouseButton.Left);
            Assert.True(panel.JsonPopup.Visible);
            var popupPlan=Assert.Single(panel.Host.Layout.Suggest((width,600)));
            panel.Host.Layout.Arrange(popupPlan,(0,0));
            using(var bitmap=new SKBitmap(width,600))
            using(var canvas=new SKCanvas(bitmap))panel.Host.OnDraw(canvas);
            panel.JsonPopup.KeyDown(KeyCode.Home,false,false);
            for(int n=0;n<i;n++)panel.JsonPopup.KeyDown(KeyCode.Down,false,false);
            panel.JsonPopup.KeyDown(KeyCode.Space,false,false);
            Assert.False(panel.JsonPopup.Visible);
            Assert.Equal<PaletteStop>(TypesetOperation.Preset(i).Stops, operation.Treatment.Value.Stops);
            Assert.Equal(source, operation.Source.Value);
            Assert.Equal(8, operation.TypographyPaletteScale.Value);
            Assert.Equal(2, operation.SvgPaletteScale.Value);
        }
        var metal = TypesetOperation.Preset(3);
        Assert.Equal(8, metal.Stops.Count);
        Assert.Equal(-9, metal.DomainMinimum);
        Assert.Equal(24, metal.DomainMaximum);
        Assert.Equal(PaletteBoundary.Transparent, metal.Lower);
        Assert.Equal(PaletteBoundary.Hold, metal.Upper);
        Assert.Equal(1.4, metal.Resolved.Evaluate(8).r, 10);
    }

    [Fact]
    public void PopupSelectionAndCancellationUseTheParameterWritePath()
    {
        using var panel=new ImagePanel(new CrystalPanelServices(),null);
        var inspector=panel.Inspector;var op=inspector.Operations.OfType<TypesetOperation>().Single();
        inspector.Select(op);inspector.SelectTypesetPage(PathArtPage.Svg);
        inspector.ShowSpecimens();Draw();
        Assert.True(panel.SpecimenPopup.Visible);
        panel.SpecimenPopup.KeyDown(KeyCode.Down,false,false);
        panel.SpecimenPopup.KeyDown(KeyCode.Space,false,false);
        Assert.False(panel.SpecimenPopup.Visible);
        Assert.Equal(PathGeometrySource.Svg,op.Source.Value);
        string selected=op.SvgSource.Value;
        inspector.ShowSpecimens();Draw();
        panel.SpecimenPopup.KeyDown(KeyCode.Escape,false,false);
        Assert.False(panel.SpecimenPopup.Visible);Assert.Equal(selected,op.SvgSource.Value);
        inspector.ShowSpecimens();Draw();
        inspector.Select(inspector.Operations[0]);Assert.False(panel.SpecimenPopup.Visible);

        void Draw()
        {
            var plan=Assert.Single(panel.Host.Layout.Suggest((480,600)));panel.Host.Layout.Arrange(plan,(0,0));
            using var bitmap=new SKBitmap(480,600);using var canvas=new SKCanvas(bitmap);
            panel.Host.OnDraw(canvas);
        }
    }

    [Fact]
    public void SourceSwitchDuringWorkerPreviewAndInvalidDraftKeepCommittedArtwork()
    {
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".png");
        WorkingImage.SavePng(new FEisel(200,160),file);
        try
        {
            using var panel=new ImagePanel(new CrystalPanelServices(),file,2);
            var inspector=panel.Inspector;var op=inspector.Operations.OfType<TypesetOperation>().Single();
            inspector.Select(op);op.Text.Value="O";
            Wait(()=>panel.IsProcessing);
            inspector.SetSvg(Square);op.SvgPaletteScale.Value=2;
            Wait(()=>panel.PreviewReady&&!panel.IsProcessing&&inspector.TypesetDiagnostics?.Source==PathGeometrySource.Svg);
            var original=panel.SelectedDocument!;
            var preview=original.Viewport.TypesetPreview;
            inspector.EditText("svg-source","<svg>");
            Assert.NotNull(inspector.ValidationError);Assert.False(panel.ApplySelectedOperation());
            panel.AfterIdle();Assert.Same(preview,original.Viewport.TypesetPreview);
            inspector.EditText("svg-source",Square);
            Assert.Null(inspector.ValidationError);
            Assert.True(panel.ApplySelectedOperation());
            // The captured worker request must use SVG even after a source switch.
            inspector.ActivateSource(PathGeometrySource.Typography);
            Wait(()=>panel.Documents.Count==2&&!panel.IsProcessing);
            Assert.NotSame(original.Image.m,panel.SelectedDocument!.Image.m);
            Assert.Contains("SVG",panel.SelectedDocument.Title);
            Assert.Equal(PathGeometrySource.Svg,inspector.TypesetDiagnostics!.Source);
            Assert.False(panel.OnCloseRequested());panel.KeepOpen();

            void Wait(Func<bool> condition)=>Assert.True(SpinWait.SpinUntil(()=>
                {panel.AfterIdle();Thread.Sleep(10);return condition();},TimeSpan.FromSeconds(60)));
        }
        finally{File.Delete(file);}
    }

    [Fact]
    public void PreviewAndFinalAgreeForSmallCanvasWithScaledPalette()
    {
        using var op=new TypesetOperation();using var preview=new TypographyFieldCache();using var final=new TypographyFieldCache();
        var source=new FEisel(128,112);var settings=Settings(op) with {PaletteScale=1.75};
        var a=preview.Render(source,settings,true);var b=final.Render(source,settings,false);
        for(int y=0;y<source.Height;y++)for(int x=0;x<source.Width;x++)Assert.Equal(a.m[y,x],b.m[y,x]);
    }
}
