using NewLib_Crystal;
using System.Drawing;
using System.Globalization;
using CrystalCatalystLibrary.net;
using CrystalImageLab.Operations;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using SkiaSharp;
using NewLib;

namespace CrystalImageLab;

/// <summary>Pilot editor policy; semantic metadata remains independent of Crystal.</summary>
internal enum ParameterEditorKind { Text, Numeric, Choice, IntegerStepper, ActiveDocument, Color, Palette }

internal enum PathArtPage { Typography, Svg, Placement, Treatment }

internal sealed class OperationInspector : IDisposable
{
    private readonly AnsiSkiaRenderer renderer;
    private readonly Action redraw;
    private readonly ImageOperation[] operations = ImageOperations.Create();
    private readonly List<(CrystalText Text, CrystalButton Button)> buttons = [];
    private readonly Dictionary<ImageOperation, ParameterEditor[]> editors = [];
    private readonly CrystalButton[] selectors;
    private readonly CrystalButton[] typesetPages;
    private readonly CrystalButton paletteActions,presetActions;
    private readonly Action closeJson;
    private bool restoring;
    private readonly CrystalButton useTypography,useSvg,specimens,loadSvg,browseSvg,toggleMarkup,revertMarkup,paletteIdentity;
    private readonly CrystalTextEditor svgFile;
    private readonly LayoutParticipant svgFileLayout;
    private readonly Action<string,Action<string>>? browseSvgPath;
    private bool markupExpanded;
    private readonly Action<Action<string>> showSpecimens;
    private readonly Action closeSpecimens;
    private TypesetOperation PathArt => operations.OfType<TypesetOperation>().Single();
    internal bool MarkupExpanded => markupExpanded;
    internal void ShowSpecimens(){closePalette();showSpecimens(s=>SetSvg(s));}
    internal void ToggleMarkup()
    {
        markupExpanded=!markupExpanded;
        buttons.Single(b=>ReferenceEquals(b.Button,toggleMarkup)).Text.Text=markupExpanded?"Hide markup ▾":"Edit SVG ▸";
        Host.InvalidateLayout();Update();
    }
    internal void ActivateSource(PathGeometrySource source){PathArt.Source.Value=source;Host.InvalidateLayout();Update();}
    internal void BrowseSvg() => browseSvgPath?.Invoke(svgFile.Text,p=>{svgFile.Text=p;ImportSvg(p);});
    internal bool ImportSvg(string file)
    {
        try
        {
            using var stream=File.OpenRead(file);
            if(stream.Length>NewLib_Skia.SvgPathGeometry.MaximumCharacters*4L)
                throw new IOException("SVG file exceeds the size limit.");
            using var reader=new StreamReader(stream,new System.Text.UTF8Encoding(false,true),true);
            var buffer=new char[NewLib_Skia.SvgPathGeometry.MaximumCharacters+1];
            int count=reader.ReadBlock(buffer,0,buffer.Length);
            if(count>NewLib_Skia.SvgPathGeometry.MaximumCharacters)throw new IOException("SVG exceeds the character limit.");
            return SetSvg(new string(buffer,0,count));
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {linkError="SVG import: "+ex.Message;Update();return false;}
    }
    internal bool SetSvg(string markup)
    {
        // Validate before modifying even the editor draft: failed imports preserve prior source and preview.
        if(((IParameter)PathArt.SvgSource).Validate(markup) is {} error){linkError=error;Update();return false;}
        linkError=null;
        var editor=editors[PathArt].Single(e=>ReferenceEquals(e.Parameter,PathArt.SvgSource));
        editor.CommitValue(markup);editor.Synchronize();
        ActivateSource(PathGeometrySource.Svg);return true;
    }
    private void RevertMarkup(){editors[PathArt].Single(e=>ReferenceEquals(e.Parameter,PathArt.SvgSource)).Synchronize();linkError=null;Update();}

    private PathArtPage typesetPage;
    internal PathArtPage SelectedPathArtPage => typesetPage;
    private readonly CrystalSlider detailSlider;
    private readonly LayoutParticipant diagnosticSummary,diagnosticTiming;
    private RectangleF diagnosticSummaryBounds,diagnosticTimingBounds;
    internal TypographyDiagnostics? TypesetDiagnostics {get;private set;}
    internal CrystalSlider DetailSlider => detailSlider;
    internal void SetTypesetDiagnostics(TypographyDiagnostics? value)
    {
        if(TypesetDiagnostics==value)return;
        TypesetDiagnostics=value;redraw();
    }
    internal bool IsTypeset => Selected is TypesetOperation;
    internal CrystalPaletteEditor TreatmentEditor => editors[operations.OfType<TypesetOperation>().Single()]
        .Single(e => e.Kind == ParameterEditorKind.Palette).Palette!;
    internal void SelectTypesetPage(PathArtPage page) {typesetPage=page;Host.InvalidateLayout();Update();}
    private readonly List<(LinkedParameterPair Pair, CrystalImage Glyph, CrystalButton Button)> links = [];
    private ICrystalOperationPreview? preview;
    private readonly ResizeOperation resize;
    private readonly AspectParameterPair aspect;
    private readonly CrystalImage aspectGlyph;
    private readonly CrystalButton aspectButton;
    private readonly CrystalButton[] percentages;
    private readonly Action<Action<rgba_f>> showPalette;
    private readonly Action closePalette;
    internal ResizePreview? CurrentResizePreview => preview as ResizePreview;
    internal AspectParameterPair Aspect => aspect;
    internal ColorParameterEditor ColorEditor => editors[resize].Single(e => e.Kind == ParameterEditorKind.Color).Color!;
    internal bool IsResize => ReferenceEquals(Selected, resize);
    private string? linkError;
    internal CrossWavePreview? CurrentPreview => preview as CrossWavePreview;
    internal bool HasPreview => preview is not null;
    internal bool IsLinked(string id) => LinkFor(editors[Selected].Single(e => e.Parameter.Id == id).Parameter)?.Pair.IsLinked == true;
    internal void ToggleLink(string id) => ToggleLink(LinkFor(editors[Selected].Single(e => e.Parameter.Id == id).Parameter)!.Value.Pair);
    internal int VisibleParameterCount => VisibleEditors().Count();
    private readonly CrystalButton reset, apply;
    private readonly LayoutParticipant details;
    private RectangleF detailBounds;
    private ImageDocument? activeDocument;
    private bool blocked;
    internal ImageOperation Selected { get; private set; }
    internal IReadOnlyList<ImageOperation> Operations => operations;
    internal CrystalLayoutHost Host { get; }
    internal string? ValidationError => (IsTypeset ? editors[Selected].Where(e=>IsActivePathParameter(e.Parameter)) : VisibleEditors()).Select(e => e.Error).FirstOrDefault(e => e is not null)
        ?? (Selected is InterpolateOperation interpolate ? interpolate.CheckSource(activeDocument) : IsResize ? resize.SizeError : null);
    internal string? EditorText(string id) => editors[Selected].Single(e => e.Parameter.Id == id).Field?.Text;
    internal ParameterEditorKind EditorKind(string id) => editors[Selected].Single(e => e.Parameter.Id == id).Kind;
    internal void Step(string id, int delta) => editors[Selected].Single(e => e.Parameter.Id == id).Step(delta);
    internal void CaptureActive(string id) => editors[Selected].Single(e => e.Parameter.Id == id).CaptureActive();

    internal OperationInspector(AnsiSkiaRenderer renderer, Func<CrystalTextEditor> createEditor, Action applyOperation, Action redraw,
        Func<ImageOperation, IParameter, ParameterEditorKind?>? presentationOverride = null, Action<Action<rgba_f>>? showPalette = null, Action? closePalette = null, Action<Action<string>>? showSpecimens = null, Action? closeSpecimens = null, Action<bool>? showJson = null, Action? closeJson = null, Action<string,Action<string>>? browseSvgPath = null)
    {
        this.renderer = renderer;
        this.browseSvgPath = browseSvgPath;
        this.redraw = redraw;
        this.showPalette = showPalette ?? (_ => { });
        this.closePalette = closePalette ?? (() => { });
        this.showSpecimens=showSpecimens??(_=>{});
        this.closeSpecimens=closeSpecimens??(()=>{});
        this.closeJson=closeJson??(()=>{});

        resize = operations.OfType<ResizeOperation>().Single();
        aspect = new(resize);
        Selected = operations[0];
        Host = new(new LayoutParticipant(Suggest, Arrange))
        {
            Background = Ion.Graphite, Border = Ion.Border, BorderThickness = 1,
            CornerRadius = 3, Padding = new SizeF(4, 3)
        };
        selectors = operations.Select(op => Button(op.Name, () => Select(op))).ToArray();
        details = Fill("Operation description", bounds => detailBounds = bounds);
        Host.Bind(details, DrawDetails);
        var cross = operations.OfType<CrossWaveOperation>().Single();
        AddLink("Amplitude", cross.AmplitudeX, cross.AmplitudeY);
        AddLink("Period", cross.PeriodX, cross.PeriodY);
        var options = new CrystalParameterEditorOptions(() =>
        {
            var field = createEditor();
            field.Padding = new SizeF(5, 1);
            return field;
        }, renderer)
        {
            ButtonStyle = Ion.TabButton,
            SliderStyle = new() { Track = Ion.Border, Accent = Ion.Cyan, Extended = Ion.Secondary, Focus = Ion.Cyan }
        };
        var catalog = new CrystalParameterEditors(options);
        catalog.Register<PaletteDefinition>(p => new CrystalPaletteEditor(p, options, this.showPalette));
        catalog.Register<rgba_f>(p => new ColorParameterEditor(p, renderer, createEditor, this.showPalette,
            new ColorEditorStyle { Accent = Ion.Cyan, Alpha = Ion.Violet, Border = Ion.Border, Extended = Ion.Secondary,
                GlyphBackground = Ion.Obsidian, Button = Ion.TabButton, LinkButton = Ion.Button }));
        catalog.Register<int>(p => new CrystalTextParameterEditor(p, options, WritePolicy(p), step: 1), "stepper");
        foreach (var operation in operations)
        {
            var rows = new List<ParameterEditor>();
            foreach (var p in operation.Parameters)
            {
                var kind = presentationOverride?.Invoke(operation, p) ?? DefaultKind(p);
                if (operation is TypesetOperation && p.Id is "text" or "svg-source")
                    catalog.Register(p, v => new CrystalTextParameterEditor(v, options with { CreateTextEditor = () =>
                    { var field = options.CreateTextEditor(); field.MultiLine = true; return field; }}));
                else if (kind == ParameterEditorKind.ActiveDocument)
                    catalog.Register(p, v => new ActiveDocumentEditor(v, options, () => activeDocument, WritePolicy(v)));
                else if (kind is ParameterEditorKind.Numeric or ParameterEditorKind.Text && (LinkFor(p) is not null || IsDimension(p)))
                    catalog.Register(p, v => new CrystalTextParameterEditor(v, options, WritePolicy(v)));
                ICrystalParameterEditor editor = catalog.Create(p, kind == ParameterEditorKind.IntegerStepper ? "stepper" : null);
                rows.Add(new ParameterEditor(this, editor, kind));
            }
            editors.Add(operation, rows.ToArray());
        }
        var typeset=operations.OfType<TypesetOperation>().Single();
        var detailEditor=editors[typeset].Single(e=>ReferenceEquals(e.Parameter,typeset.GeometricDetail));
        detailSlider=new(()=> (float)typeset.GeometricDetail.Value,
            v=>detailEditor.Commit(Math.Round((double)v,3)),.1f,4f,CrystalSliderMode.Open)
            {Style=options.SliderStyle};
        Host.Bind(detailSlider.Layout,detailSlider.OnDraw,detailSlider,detailSlider);
        typeset.GeometricDetail.ValueChanged+=DetailChanged;
        diagnosticSummary=Fill("Typeset field counts",r=>diagnosticSummaryBounds=r);
        diagnosticTiming=Fill("Typeset field timing",r=>diagnosticTimingBounds=r);
        Host.Bind(diagnosticSummary,canvas=>DrawText(canvas,diagnosticSummaryBounds,
            TypesetDiagnostics is {} d?$"{d.Primitives:N0} edges · {d.Regions:N0} regions · {d.Samples:N0} samples":
            "Geometry · waiting for a completed render",Ion.Secondary));
        Host.Bind(diagnosticTiming,canvas=>DrawText(canvas,diagnosticTimingBounds,
            TypesetDiagnostics is {} d?$"{(d.Preview?"Preview":"Final")} {(d.Source==PathGeometrySource.Svg?"SVG":"Typography")} · {d.Detail:G3} px · {(d.CacheHit?"distance field cached":$"field {d.FieldMilliseconds/1000:F2}s · fill {(d.FillPreparationMilliseconds+d.FillMilliseconds)/1000:F2}s")}":
            "Detail is measured in source-image pixels",Ion.Violet));
        aspectGlyph = new CrystalImage(Ion.LockGlyph(true), ownsImage: true);
        aspectButton = new CrystalButton(image: aspectGlyph) { Style = Ion.Button with { Padding = new SizeF(2, 2) } };
        aspectButton.Activated += _ => ToggleAspect();
        Host.Bind(aspectButton);
        percentages = new[] { 25, 50, 100, 200 }.Select(n => Button(n + "%", () => Percentage(n))).ToArray();
        useTypography=Button("Use Typography",()=>ActivateSource(PathGeometrySource.Typography));
        useSvg=Button("Use SVG",()=>ActivateSource(PathGeometrySource.Svg));
        specimens=Button("Specimens ▸",ShowSpecimens);
        svgFile=createEditor();svgFile.Padding=new(5,1);
        svgFileLayout=Fill("SVG file path",r=>svgFile.Bounds=r);
        Host.Bind(svgFileLayout,svgFile.OnDraw,svgFile,svgFile);
        loadSvg=Button("Load SVG",()=>ImportSvg(svgFile.Text));
        browseSvg=Button("Browse",BrowseSvg);
        toggleMarkup=Button("Edit SVG ▸",ToggleMarkup);
        revertMarkup=Button("Revert draft",RevertMarkup);
        paletteIdentity=Button("Identity",()=>{var p=PathArt.ActivePaletteScale; p.Value=1; editors[PathArt].Single(e=>ReferenceEquals(e.Parameter,p)).Synchronize();});
        typeset.Source.ValueChanged+=SourceChanged;
        typesetPages = Enum.GetValues<PathArtPage>().Select(page=>Button(page==PathArtPage.Svg?"SVG":page.ToString(),()=>
        { this.closePalette(); this.closeSpecimens(); SelectTypesetPage(page); })).ToArray();
        paletteActions=Button("Palette ▸",()=>showJson?.Invoke(true));
        presetActions=Button("Preset ▸",()=>showJson?.Invoke(false));
        reset = Button("Defaults", Reset);
        apply = Button("Apply →", applyOperation);
        foreach (var (pair, _, _) in links)
        {
            pair.SetLinked(true);
            pair.LinkChanged += () => LinkChanged(pair);
        }
        aspect.Changed += AspectChanged;
        // Initial glyphs already represent the linked state.
        Update();
    }

    internal string CapturePalette()=>PaletteJson.Capture(PathArt.Treatment.Value);
    internal string CapturePreset()=>OperationPresetJson.Capture(Selected);

    internal bool RestorePalette(string json,out string? error)
    {
        if(!PaletteJson.TryParse(json,out var document,out error))return false;
        if(((IParameter)PathArt.Treatment).Validate(document!.Value) is {} invalid){error=invalid;return false;}
        PathArt.Treatment.Value=document.Value;
        editors[PathArt].Single(e=>ReferenceEquals(e.Parameter,PathArt.Treatment)).Synchronize();
        linkError=null;Update();return true;
    }

    internal bool RestorePreset(string json,out string? error)
    {
        if(!OperationPresetJson.TryPrepare(json,operations,out var preset,out error))return false;
        var operation=preset!.Operation;
        // These are presentation links, not persisted configuration. Withdraw them
        // before explicit assignments so one value cannot rewrite another.
        // All application parameters are local storage, with deterministic validation.
        restoring=true;
        try
        {
            foreach(var (pair,_,_) in links)
                if(operation.Parameters.Contains(pair.First)&&pair.IsLinked)
                {
                    var assignments=preset.Restoration.Assignments;
                    if(!Equals(assignments.Single(a=>ReferenceEquals(a.Parameter,pair.First)).Value,
                        assignments.Single(a=>ReferenceEquals(a.Parameter,pair.Second)).Value))
                        pair.SetLinked(false);
                }
            if(ReferenceEquals(operation,resize)&&aspect.IsLinked)aspect.SetLinked(false);
            preset.Restoration.Commit();
            Select(operation);
            foreach(var editor in editors[operation])editor.Synchronize();
            linkError=null;
        }
        finally{restoring=false;Host.InvalidateLayout();Update();}
        // Preview is polled after the UI event returns; no intermediate request is submitted.
        return true;
    }

    internal void Select(ImageOperation operation)
    {
        if (!editors.ContainsKey(operation)) throw new ArgumentException("Unknown operation.");
        if (ReferenceEquals(Selected, operation)) return;
        closePalette();closeSpecimens();closeJson();
        WithdrawPreview();
        Selected = operation;
        SetTypesetDiagnostics(null);
        linkError = null;
        preview = operation switch
        {
            CrossWaveOperation wave => new CrossWavePreview(wave, renderer),
            ResizeOperation r => new ResizePreview(r, aspect, renderer),
            _ => null
        };
        if (preview is not null)
        {
            preview.SetAspect(DocumentAspect);
            Host.Bind(preview.Layout, preview.Draw, null, preview);
        }
        Update();
        Host.InvalidateLayout();
    }

    internal static ParameterEditorKind DefaultKind(IParameter parameter) =>
        parameter.Meta.ValueType == typeof(PaletteDefinition) ? ParameterEditorKind.Palette :
        parameter.Meta.ValueType == typeof(rgba_f) ? ParameterEditorKind.Color :
        parameter.Meta.PermittedValues is { Count: > 0 } ? ParameterEditorKind.Choice :
        parameter.Meta.ValueType == typeof(int) || parameter.Meta.ValueType == typeof(float) ||
        parameter.Meta.ValueType == typeof(double) ? ParameterEditorKind.Numeric : ParameterEditorKind.Text;

    internal void SetContext(ImageDocument? document, bool busy)
    {
        if (!ReferenceEquals(activeDocument, document) && document is not null)
            aspect.SetSource(document.Image.Width, document.Image.Height);
        activeDocument = document;
        blocked = busy;
        preview?.SetAspect(DocumentAspect);
        Update();
    }

    internal void DocumentClosed(ImageDocument document)
    {
        foreach (var op in operations.OfType<InterpolateOperation>())
            if (ReferenceEquals(op.Secondary.Value, document)) op.Secondary.Value = null;
    }

    internal void Reset()
    {
        linkError = null;
        if (IsResize)
        {
            aspect.ResetSize();
            foreach (var editor in VisibleEditors())
            {
                if (IsDimension(editor.Parameter)) editor.Synchronize();
                else editor.Reset();
            }
        }
        else foreach (var editor in (IsTypeset ? editors[Selected] : VisibleEditors()).ToArray()) editor.Reset();
        foreach (var editor in editors[Selected].Except(VisibleEditors())) editor.Synchronize();
        Update();
    }

    internal void EditText(string id, string value) => editors[Selected].Single(e => e.Parameter.Id == id).EditText(value);
    internal void ChooseNext(string id) => editors[Selected].Single(e => e.Parameter.Id == id).ChooseNext();
    internal bool TextInput(string value)
    {
        if (Host.FocusedLeaf is not CrystalTextEditor field || field.IsReadOnly) return false;
        field.TextInput(value);
        return true;
    }

    private bool IsDimension(IParameter p) => ReferenceEquals(p, resize.Width) || ReferenceEquals(p, resize.Height);
    internal void ToggleAspect()
    {
        linkError = null;
        try { aspect.SetLinked(!aspect.IsLinked); }
        catch (ArgumentException error) { linkError = error.Message; }
        Update();
    }
    internal void Percentage(int value)
    {
        linkError = null;
        try
        {
            aspect.Percentage(value);
            foreach (var e in editors[resize].Where(e => IsDimension(e.Parameter))) e.Synchronize();
        }
        catch (ArgumentException error) { linkError = error.Message; }
        Update();
    }
    private void AspectChanged()
    {
        aspectGlyph.Image = Ion.LockGlyph(aspect.IsLinked);
        foreach (var e in editors[resize].Where(e => IsDimension(e.Parameter))) e.Synchronize();
        Update();
    }

    private float DocumentAspect => activeDocument is { } d ? (float)d.Image.Width / d.Image.Height : 1;

    private (LinkedParameterPair Pair, CrystalImage Glyph, CrystalButton Button)? LinkFor(IParameter parameter)
    {
        foreach (var link in links)
            if (ReferenceEquals(parameter, link.Pair.First) || ReferenceEquals(parameter, link.Pair.Second)) return link;
        return null;
    }

    private bool IsActivePathParameter(IParameter p) => p.Id switch
    {
        "text" or "family" or "style" or "size" or "letter-spacing" or "line-spacing" or "alignment" or "fit" or "text-palette-scale"
            => PathArt.Source.Value==PathGeometrySource.Typography,
        "svg-source" or "svg-size" or "interpretation" or "svg-palette-scale"
            => PathArt.Source.Value==PathGeometrySource.Svg,
        _=>true
    };
    private void SourceChanged(IParameter _){linkError=null;Host.InvalidateLayout();Update();}
    private IEnumerable<ParameterEditor> VisibleEditors() => editors[Selected].Where(e =>
    {
        if(IsTypeset)
        {
            string id=e.Parameter.Id;
            if(id=="geometry-source")return false;
            if(id=="geometric-detail")return typesetPage is PathArtPage.Typography or PathArtPage.Svg;
            if(id is "text-palette-scale" or "svg-palette-scale")return typesetPage==PathArtPage.Treatment&&IsActivePathParameter(e.Parameter);
            if(id=="svg-source")return typesetPage==PathArtPage.Svg&&markupExpanded;
            var page=id is "treatment" or "opacity"?PathArtPage.Treatment:
                id is "x" or "y" or "rotation" or "anchor"?PathArtPage.Placement:
                id is "svg-size" or "interpretation"?PathArtPage.Svg:PathArtPage.Typography;
            return page==typesetPage;
        }
        var pair = LinkFor(e.Parameter)?.Pair;
        return pair is null || !pair.IsLinked || !ReferenceEquals(e.Parameter, pair.Second);
    });

    private void AddLink(string name, IParameter first, IParameter second)
    {
        var pair = new LinkedParameterPair(name, first, second);
        var glyph = new CrystalImage(Ion.LockGlyph(true), ownsImage: true);
        var button = new CrystalButton(image: glyph)
        {
            Style = Ion.Button with { Padding = new SizeF(2, 2) },
            Cursor = new StandardCrystalCursor(CrystalCursor.Hand)
        };
        button.Activated += _ => ToggleLink(pair);
        Host.Bind(button);
        links.Add((pair, glyph, button));
    }

    private void ToggleLink(LinkedParameterPair pair)
    {
        linkError = null;
        try { pair.SetLinked(!pair.IsLinked); }
        catch (Exception error) { linkError = error.Message; }
        Update();
    }

    private void LinkChanged(LinkedParameterPair pair)
    {
        var link = links.Single(l => ReferenceEquals(l.Pair, pair));
        link.Glyph.Image = Ion.LockGlyph(pair.IsLinked);
        foreach (var editor in editors.Values.SelectMany(e => e))
            if (ReferenceEquals(editor.Parameter, pair.First) || ReferenceEquals(editor.Parameter, pair.Second))
                editor.Synchronize();
        Host.InvalidateLayout();
        Update();
    }

    private void WithdrawPreview()
    {
        if (preview is null) return;
        Host.Unbind(preview.Layout);
        preview.Dispose();
        preview = null;
    }

    private void Update()
    {
        if(restoring)return;
        for (int i = 0; i < selectors.Length; i++)
        {
            var style = ReferenceEquals(operations[i], Selected) ? Ion.TabButton with { Border = Ion.Cyan, Background = Ion.Obsidian } : Ion.TabButton;
            if (selectors[i].Style != style) selectors[i].Style = style;
        }
        for(int i=0;i<typesetPages.Length;i++)
        {
            var style=i==(int)typesetPage?Ion.TabButton with {Border=Ion.Cyan,Background=Ion.Obsidian}:Ion.TabButton;
            if(typesetPages[i].Style!=style)typesetPages[i].Style=style;
        }
        var activeStyle=Ion.TabButton with {Border=Ion.Cyan,Background=Ion.Obsidian};
        if(useTypography is not null)useTypography.Style=PathArt.Source.Value==PathGeometrySource.Typography?activeStyle:Ion.TabButton;
        if(useSvg is not null)useSvg.Style=PathArt.Source.Value==PathGeometrySource.Svg?activeStyle:Ion.TabButton;
        reset.Enabled = Selected.Parameters.Count > 0;
        apply.Enabled = activeDocument is not null && !blocked && ValidationError is null;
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

    // The inspector asks for the space its active presentation needs, not a fixed
    // fraction of a maximized window. The preview shares the control rows when wide.
    private const float RowHeight = 26;
    private const float MaximumContentWidth = 1240;
    private const float CompactWidth = 1000;

    private (int Columns, int Rows, bool Compact, bool SidePreview, float PreviewHeight) LayoutMetrics(float width, int count)
    {
        int columns = width >= 670 ? selectors.Length : 4;
        int selectorRows = (selectors.Length + columns - 1) / columns;
        bool compact = preview is not null && width >= CompactWidth && (IsResize || Selected is CrossWaveOperation);
        bool sidePreview = preview is not null && width >= 700;
        // Resize: four dimensions/choices, shortcuts, actions; RGBA: six rows.
        // CrossWave: two groups of up to four rows, then actions.
        if(IsTypeset)
        {
            int content=typesetPage switch
            {
                PathArtPage.Typography=>1+3+(count-1+(width>=800?1:0))/(width>=800?2:1)+2,
                PathArtPage.Placement=>4,
                PathArtPage.Treatment=>TreatmentEditor.PreferredRows+3,
                _=>3+3+(markupExpanded?6:0)+2
            };
            return(columns,selectorRows+1+1+content+1,false,false,0);
        }
        int rows = compact ? (IsResize ? 6 : 5) : count + 1 + (IsResize ? 6 : 0);
        return (columns, selectorRows + 1 + rows, compact, sidePreview,
            preview is not null && !sidePreview ? 100 : 0);
    }

    internal float PreferredHeight(float width)
    {
        float contentWidth = Math.Min(MaximumContentWidth, Math.Max(0, width - 2 * Host.Padding.Width));
        var metrics = LayoutMetrics(contentWidth, VisibleParameterCount);
        return RowHeight * metrics.Rows + metrics.PreviewHeight + 2 * Host.Padding.Height;
    }

    private IEnumerable<LayoutProposition> Suggest(LayoutParticipant owner, (float Width, float Height) size, LayoutOrientation orientation)
    {
        var slots = new List<LayoutSlot>();
        // Keep fields and buttons within comfortable reach on very wide monitors.
        float w = Math.Min(size.Width, MaximumContentWidth), h = size.Height;
        float origin = (size.Width - w) / 2;
        var current = VisibleEditors().ToArray();
        var metrics = LayoutMetrics(w, current.Length);
        int selectorRows = (selectors.Length + metrics.Columns - 1) / metrics.Columns;
        float previewHeight = Math.Min(metrics.PreviewHeight, h * (IsResize ? .18f : .28f));
        float row = Math.Min(RowHeight, Math.Max(0, h - previewHeight) / metrics.Rows);
        for (int i = 0; i < selectors.Length; i++)
        {
            int line = i / metrics.Columns;
            int count = Math.Min(metrics.Columns, selectors.Length - line * metrics.Columns);
            Add(selectors[i].Layout, (i % metrics.Columns) * w / count, line * row, w / count - 2, row);
        }
        float y = row * selectorRows;
        Add(details, 4, y, w - 8, row);
        y += row;
        float contentTop = y;

        if(IsTypeset)
        {
            for(int i=0;i<typesetPages.Length;i++) Add(typesetPages[i].Layout,i*w/typesetPages.Length,y,w/typesetPages.Length-2,row);
            y+=row;
            if(typesetPage==PathArtPage.Typography)
            {
                Add(useTypography.Layout,0,y,w-4,row);y+=row;
                var text=current.Single(e=>e.Parameter.Id=="text");
                Add(text.Label,4,y,w*.18f,3*row);
                Add(text.Layout,w*.18f,y,w*.82f-4,3*row);
                y+=3*row;
                var rest=current.Where(e=>e!=text).ToArray();
                int cols=w>=800?2:1;
                for(int i=0;i<rest.Length;i++) AddEditor(rest[i],i%cols*w/cols,y+i/cols*row,w/cols);
                y+=(rest.Length+cols-1)/cols*row;
                Add(diagnosticSummary,4,y,w-8,row);y+=row;
                Add(diagnosticTiming,4,y,w-8,row);y+=row;
            }
            else if(typesetPage==PathArtPage.Placement)
            {
                foreach(var editor in current){AddEditor(editor,0,y,w);y+=row;}
            }
            else if(typesetPage==PathArtPage.Svg)
            {
                Add(useSvg.Layout,0,y,w*.5f-2,row);Add(specimens.Layout,w*.5f,y,w*.5f-2,row);y+=row;
                Add(svgFileLayout,0,y,w*.47f-2,row);Add(browseSvg.Layout,w*.47f,y,w*.24f-2,row);Add(loadSvg.Layout,w*.71f,y,w*.29f-2,row);y+=row;
                foreach(var editor in current.Where(e=>e.Parameter.Id!="svg-source")){AddEditor(editor,0,y,w);y+=row;}
                Add(toggleMarkup.Layout,0,y,w*.6f-2,row);Add(revertMarkup.Layout,w*.6f,y,w*.4f-2,row);y+=row;
                if(markupExpanded)
                {
                    var markup=current.Single(e=>e.Parameter.Id=="svg-source");
                    Add(markup.Layout,4,y,w-8,6*row);y+=6*row;
                }
                Add(diagnosticSummary,4,y,w-8,row);y+=row;
                Add(diagnosticTiming,4,y,w-8,row);y+=row;
            }
            else
            {
                var palette=current.Single(e=>e.Kind==ParameterEditorKind.Palette);
                Add(paletteActions.Layout,0,y,w-4,row);
                y+=row;
                Add(palette.Layout,4,y,w-8,TreatmentEditor.PreferredRows*row);y+=TreatmentEditor.PreferredRows*row;
                AddEditor(current.Single(e=>e.Parameter.Id=="opacity"),0,y,w);y+=row;
                AddEditor(current.Single(e=>e.Parameter.Id.EndsWith("palette-scale")),0,y,w*.77f);
                Add(paletteIdentity.Layout,w*.77f,y,w*.23f-2,row);y+=row;
            }
            AddActions(0,y,w);
        }
        else if (metrics.Compact)
        {
            // Independent columns, rather than a tall list. Keep related controls
            // together even when an equality pair is unlocked.
            float leftWidth = w * .34f, middleWidth = w * .36f;
            if (IsResize)
            {
                var color = current.Single(e => e.Kind == ParameterEditorKind.Color);
                foreach (var editor in current.Where(e => !ReferenceEquals(e, color)))
                {
                    AddEditor(editor, 0, y, leftWidth);
                    y += row;
                }
                AddShortcuts(0, y, leftWidth);
                AddEditor(color, leftWidth, contentTop, middleWidth);
                AddActions(0, y + row, leftWidth);
            }
            else
            {
                var left = current.Where(e => LinkFor(e.Parameter) is not null).ToArray();
                var middle = current.Where(e => LinkFor(e.Parameter) is null).ToArray();
                for (int i = 0; i < left.Length; i++)
                    AddEditor(left[i], 0, contentTop + i * row, leftWidth);
                for (int i = 0; i < middle.Length; i++)
                    AddEditor(middle[i], leftWidth, contentTop + i * row, middleWidth);
                AddActions(0, contentTop + Math.Max(left.Length, middle.Length) * row, leftWidth + middleWidth);
            }
            float previewX = leftWidth + middleWidth;
            Add(preview!.Layout, previewX + 4, contentTop, w - previewX - 8, h - contentTop);
        }
        else
        {
            float controlsWidth = metrics.SidePreview ? w * .60f : preview is null ? Math.Min(w, 620) : w;
            foreach (var editor in current)
            {
                AddEditor(editor, 0, y, controlsWidth);
                y += editor.Kind == ParameterEditorKind.Color ? 6 * row : row;
            }
            if (IsResize) { AddShortcuts(0, y, controlsWidth); y += row; }
            AddActions(0, y, controlsWidth);
            y += row;
            if (preview is not null)
            {
                if (metrics.SidePreview) Add(preview.Layout, controlsWidth + 4, contentTop, w - controlsWidth - 8, h - contentTop);
                else Add(preview.Layout, 4, y, w - 8, h - y);
            }
        }
        yield return new(owner, size, "Operation inspector", orientation, slots);

        void AddEditor(ParameterEditor editor, float x, float top, float width)
        {
            if (editor.Kind == ParameterEditorKind.Color)
            {
                Add(editor.Label, x + 4, top, width - 8, row);
                Add(editor.Layout, x + 4, top + row, width - 8, 5 * row);
                return;
            }
            if (editor.Parameter.Id=="geometric-detail" && IsTypeset)
            {
                Add(editor.Label,x+4,top,width*.43f-4,row);
                Add(editor.Layout,x+width*.43f,top,width*.25f,row);
                Add(detailSlider.Layout,x+width*.69f,top,width*.31f-4,row);
                return;
            }
            var link = LinkFor(editor.Parameter);
            bool aspectToggle = IsResize && ReferenceEquals(editor.Parameter, resize.Width);
            bool showToggle = link is { } l && ReferenceEquals(editor.Parameter, l.Pair.First);
            float toggleWidth = (showToggle || aspectToggle) ? Math.Min(30, width / 7) : 0;
            float labelWidth = width * .53f;
            Add(editor.Label, x + 4, top, labelWidth - 4, row);
            Add(editor.Layout, x + labelWidth, top, width - labelWidth - toggleWidth - 4, row);
            if (showToggle) Add(link!.Value.Button.Layout, x + width - toggleWidth, top, toggleWidth, row);
            if (aspectToggle) Add(aspectButton.Layout, x + width - toggleWidth, top, toggleWidth, row);
        }

        void AddShortcuts(float x, float top, float width)
        {
            for (int i = 0; i < percentages.Length; i++)
                Add(percentages[i].Layout, x + width * i / percentages.Length, top, width / percentages.Length - 2, row);
        }

        void AddActions(float x, float top, float width)
        {
            float third=width/3;
            Add(reset.Layout,x+4,top,Math.Min(140,third-6),row);
            Add(presetActions.Layout,x+third,top,Math.Min(140,third-2),row);
            Add(apply.Layout,x+width-Math.Min(150,third),top,Math.Min(150,third),row);
        }

        void Add(ILayoutParticipant layout, float x, float top, float width, float height)
        {
            if (width > 0 && height > 0 && layout.Suggest((width, height)).FirstOrDefault() is { } p)
                slots.Add(new(p, (origin + x, top)));
        }
    }

    private static void Arrange(LayoutProposition plan, (float X, float Y) at)
    {
        foreach (var slot in plan.Children)
            slot.Proposition.Participant.Arrange(slot.Proposition, (at.X + slot.Offset.X, at.Y + slot.Offset.Y));
    }

    private void DrawDetails(SKCanvas canvas)
    {
        string? error = ValidationError ?? linkError;
        string description=IsTypeset?$"Active: {(PathArt.Source.Value==PathGeometrySource.Svg?"SVG":"Typography")} · drag preview; Apply full resolution":Selected.Description;
        if (detailBounds.Width > 0 && detailBounds.Height > 0)
        {
            using var paint = new SKPaint { Color = Ion.Border, StrokeWidth = 1 };
            canvas.DrawLine(detailBounds.Left, detailBounds.Top + .5f, detailBounds.Right, detailBounds.Top + .5f, paint);
        }
        DrawText(canvas, detailBounds, error ?? description, error is null ? Ion.Violet : Ion.Amber);
    }

    private void DrawText(SKCanvas canvas, RectangleF area, string text, SKColor color)
    {
        if (area.Width <= 0 || area.Height <= 0) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.ClipRect(new SKRect(area.Left, area.Top, area.Right, area.Bottom));
        using var paint = new SKPaint { IsAntialias = true, Color = color };
        using var font = new SKFont(renderer.GetTypeface(Ion.Family), Math.Min(area.Width < 220 ? 11 : 13, area.Height * .75f));
        canvas.DrawText(text, area.Left + 3, area.Top + (area.Height + font.Size) * .5f - 1, font, paint);
    }

    private void DetailChanged(IParameter _) => detailSlider.Refresh();

    public void Dispose()
    {
        operations.OfType<TypesetOperation>().Single().GeometricDetail.ValueChanged-=DetailChanged;
        WithdrawPreview();
        Host.Dispose();
        PathArt.Source.ValueChanged-=SourceChanged;
        svgFile.Dispose();
        detailSlider.Dispose();
        aspect.Changed -= AspectChanged;
        aspect.Dispose();
        aspectButton.Dispose(); aspectGlyph.Dispose();
        foreach (var (pair, glyph, button) in links) { pair.Dispose(); button.Dispose(); glyph.Dispose(); }
        foreach (var editor in editors.Values.SelectMany(x => x)) editor.Dispose();
        foreach (var (text, button) in buttons) { button.Dispose(); text.Dispose(); }
        foreach(var op in operations.OfType<IDisposable>())op.Dispose();
    }

    private CrystalParameterWritePolicy WritePolicy(IParameter parameter) => new(value =>
    {
        var pair = LinkFor(parameter)?.Pair;
        if (pair?.IsLinked == true) return pair.Validate(value);
        return IsDimension(parameter) && value is int size
            ? aspect.Validate(ReferenceEquals(parameter, resize.Width), size) : null;
    }, value =>
    {
        linkError = null;
        var pair = LinkFor(parameter)?.Pair;
        if (IsDimension(parameter) && value is int size)
            aspect.Edit(ReferenceEquals(parameter, resize.Width), size);
        else if (pair?.IsLinked == true) pair.Set(value);
        else parameter.UntypedValue = value;
    });

    // Inspector owns labels and layout policy, not editor implementation.
    private sealed class ParameterEditor : IDisposable
    {
        private readonly OperationInspector inspector;
        private readonly ICrystalParameterEditor editor;
        private RectangleF labelBounds;
        internal IParameter Parameter => editor.Parameter;
        internal ParameterEditorKind Kind { get; }
        internal CrystalTextEditor? Field => (editor as CrystalTextParameterEditor)?.Field;
        internal ILayoutParticipant Label { get; }
        internal ILayoutParticipant Layout => editor.Host.Layout;
        internal string? Error => editor.ValidationError;
        internal ColorParameterEditor? Color => editor as ColorParameterEditor;
        internal CrystalPaletteEditor? Palette => editor as CrystalPaletteEditor;

        internal ParameterEditor(OperationInspector inspector, ICrystalParameterEditor editor, ParameterEditorKind kind)
        {
            this.inspector = inspector;
            this.editor = editor;
            Kind = kind;
            Label = Fill("Parameter label", r => labelBounds = r);
            inspector.Host.Bind(Label, DrawLabel);
            inspector.Host.Bind(editor.Host);
            editor.ValidationChanged += inspector.Update;
            Parameter.ValueChanged += ValueChanged;
        }

        private void ValueChanged(IParameter _) => inspector.Update();
        private static string Format(object? value) => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        private void DrawLabel(SKCanvas canvas)
        {
            var pair = inspector.LinkFor(Parameter)?.Pair;
            bool linked = pair?.IsLinked == true;
            string label = linked ? pair!.Name + " X/Y" : Parameter.Meta.Name;
            if (linked) label += " (relative)";
            else if (Parameter.Meta.Units is { } units) label += " (" + units + ")";
            if (Parameter.Id!="geometric-detail" && !Parameter.Id.EndsWith("palette-scale") && Parameter.Meta.Range is { } range) label += $"  [{Format(range.Minimum)}–{Format(range.Maximum)}]";
            if (Kind == ParameterEditorKind.ActiveDocument)
                label += ": " + ((Parameter.UntypedValue as ImageDocument)?.Title.Replace('\n', ' ').Replace('\r', ' ') ?? "not captured");
            inspector.DrawText(canvas, labelBounds, label, Ion.Foreground);
        }

        internal void EditText(string text) => (Field ?? throw new InvalidOperationException("Not a text editor.")).Text = text;
        internal void Commit(double value) => ((CrystalParameterEditor)editor).TryCommit(value);
        internal void CommitValue(object value) => ((CrystalParameterEditor)editor).TryCommit(value);
        internal void Step(int delta) => ((CrystalTextParameterEditor)editor).Step(delta);
        internal void ChooseNext() => ((CrystalChoiceParameterEditor)editor).ChooseNext();
        internal void CaptureActive() => ((ActiveDocumentEditor)editor).Capture();
        internal void Synchronize() => editor.Synchronize();
        internal void Reset()
        {
            if (editor is CrystalParameterEditor standard) standard.TryCommit(Parameter.Meta.DefaultValue);
            else if (Color is { } color) color.SetColor((rgba_f)Parameter.Meta.DefaultValue!);
            else Parameter.Reset();
            if (editor.ValidationError is null) editor.RevertDraft();
        }
        public void Dispose()
        {
            editor.ValidationChanged -= inspector.Update;
            Parameter.ValueChanged -= ValueChanged;
            editor.Dispose();
        }
    }

    // Application-specific offering: the semantic value is a document identity.
    private sealed class ActiveDocumentEditor : CrystalParameterEditor
    {
        private readonly CrystalText label;
        private readonly CrystalButton button;
        private readonly Func<ImageDocument?> active;
        internal ActiveDocumentEditor(IParameter parameter, CrystalParameterEditorOptions options,
            Func<ImageDocument?> active, CrystalParameterWritePolicy policy)
            : this(parameter, options, active, policy, new CrystalText("Use active tab", options.Renderer)) { }
        private ActiveDocumentEditor(IParameter parameter, CrystalParameterEditorOptions options,
            Func<ImageDocument?> active, CrystalParameterWritePolicy policy, CrystalText label)
            : this(parameter, active, policy, label, new CrystalButton(label) { Style = options.ButtonStyle }) { }
        private ActiveDocumentEditor(IParameter parameter, Func<ImageDocument?> active,
            CrystalParameterWritePolicy policy, CrystalText label, CrystalButton button)
            : base(parameter, new CrystalLayoutHost(button.Layout), policy)
        {
            this.label = label; this.button = button; this.active = active;
            button.Enabled = !parameter.IsReadOnly;
            button.Activated += _ => Capture();
            Host.Bind(button);
            Initialize();
        }
        internal void Capture() { if (active() is { } document) TryCommit(document); }
        protected override void Present(object? actual, bool preserveDraft) { }
        protected override void DisposePresentation() { button.Dispose(); label.Dispose(); }
    }
}
