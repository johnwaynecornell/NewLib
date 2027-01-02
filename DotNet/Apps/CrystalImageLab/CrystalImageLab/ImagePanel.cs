using NewLib_Crystal;
using System.Drawing;
using System.Text;
using JWCEssentials.net;
using JWCEssentials.net.FileSystems;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using CrystalImageLab.Operations;
using SkiaSharp;

namespace CrystalImageLab;

internal sealed class ImagePanel : ICrystalPanel
{
    private readonly AnsiSkiaRenderer renderer = new() { FontFamily = Ion.Family, FontSize = 15 };
    private readonly CrystalTextEditor input, output;
    private readonly CrystalText openLabel, saveLabel, discardLabel, keepLabel;
    private readonly CrystalButton open, save, discard, keep, browseOpen, browseSave;
    private readonly CrystalText browseOpenLabel, browseSaveLabel;
    private readonly FilePickerOverlay filePicker;
    internal OperationInspector Inspector { get; }
    private DocumentTab? pendingDiscard;
    private readonly ProcessingWorker processing;
    private readonly NamedColorPalette palette;
    internal NamedColorPalette Palette => palette;
    private readonly SvgSpecimenPopup svgSpecimens;
    private readonly JsonObjectPopup jsonPopup;
    private readonly CrystalPanelServices services;
    internal JsonObjectPopup JsonPopup=>jsonPopup;
    internal FilePickerOverlay FilePicker=>filePicker;
    internal SvgSpecimenPopup SpecimenPopup => svgSpecimens;
    private readonly IonOrbit orbit = new();
    private readonly Action? requestClose;
    private bool closePrompt, closeAuthorized;
    private string? processingLabel;
    private (ImageDocument Document, TypesetSettings Settings)? previewRequested;
    private (ImageDocument Document, TypesetSettings Settings)? previewDesired;
    private long previewChangedAt;
    private ImageDocument? previewDocument;
    private TypesetSettings? publishedPreview;
    private (ImageDocument Document, TypesetSettings Settings)? suppressPreview;
    internal bool PreviewReady => previewDocument?.Viewport.TypesetPreview is not null;
    private bool CanDrag(ImageDocument d) => !closePrompt && Inspector.Selected is TypesetOperation && ReferenceEquals(d,SelectedDocument);
    private void Drag(ImageDocument d,float dx,float dy)
    {
        if(!CanDrag(d)||Inspector.Selected is not TypesetOperation t)return;
        t.X.Value=Math.Clamp(t.X.Value+dx,-2,3); t.Y.Value=Math.Clamp(t.Y.Value+dy,-2,3);
        ShiftPreview(d,t.Settings);
    }
    internal bool IsProcessing => processing.IsBusy;
    internal bool ClosePrompt => closePrompt;
    internal ImageDocument? PendingDiscard => pendingDiscard?.Document;
    private readonly LayoutParticipant header, inputLayout, outputLayout, footer;
    private RectangleF headerArea, footerArea;
    private readonly CrystalTabSource documents = new();
    private readonly CrystalTabs tabs;
    private ImageDocument? previousDocument;
    internal ImageDocument? SelectedDocument => (tabs.SelectedItem as DocumentTab)?.Document;
    internal IReadOnlyList<ImageDocument> Documents => documents.Items.Cast<DocumentTab>().Select(t => t.Document).ToArray();
    private string status = "Enter or paste an image path, then choose Open.";
    private bool failure, disposed;

    public ImagePanel(CrystalPanelServices services, string? initialPath, int workers = 0)
    {
        this.services=services;
        requestClose = services.RequestClose;
        palette = new(renderer, CrystalListStyle.Default with { Background = Ion.Graphite, Border = Ion.Cyan, Current = Ion.Cyan, Hover = Ion.Border }, Ion.Foreground);
        svgSpecimens=new(renderer,CrystalListStyle.Default with { Background=Ion.Graphite,Border=Ion.Cyan,Current=Ion.Cyan,Hover=Ion.Border },Ion.Foreground);
        filePicker = new(renderer, services);
        jsonPopup=new(renderer,()=>CreateEditor(services), (mode, path, accept) =>
            Browse(new(mode, [".json"], ".json"), path, accept));
        input = CreateEditor(services);
        output = CreateEditor(services);
        openLabel = new("Open", renderer);
        saveLabel = new("Save PNG", renderer);
        open = CreateButton(openLabel, Open);
        save = CreateButton(saveLabel, Save);
        browseOpenLabel = new("Browse", renderer); browseSaveLabel = new("Browse", renderer);
        browseOpen = CreateButton(browseOpenLabel, BrowseImage);
        browseSave = CreateButton(browseSaveLabel, BrowseExport);
        browseSave.Enabled = false;
        save.Enabled = false;
        discardLabel = new("Discard", renderer);
        keepLabel = new("Keep", renderer);
        discard = CreateButton(discardLabel, () => { if (closePrompt) ConfirmClose(); else ConfirmDiscard(); });
        discard.Style = Ion.Button with { Border = Ion.Amber, Font = Ion.Button.Font with { Foreground = Ion.Amber } };
        keep = CreateButton(keepLabel, () => { if (closePrompt) KeepOpen(); else CancelDiscard(); });
        Inspector = new(renderer, () => CreateEditor(services), () => ApplySelectedOperation(), () => RedrawRequested?.Invoke(),
            (operation, parameter) => (operation.Id, parameter.Id) switch
            {
                ("smooth", "radius") => ParameterEditorKind.IntegerStepper,
                ("interpolate", "secondary") => ParameterEditorKind.ActiveDocument,
                _ => null
            }, callback=>{svgSpecimens.Cancel();jsonPopup.Cancel();palette.Show(callback);}, palette.Cancel,
            callback=>{palette.Cancel();jsonPopup.Cancel();svgSpecimens.Show(callback);},svgSpecimens.Cancel,ShowJsonActions,jsonPopup.Cancel, (path, accept) => Browse(new(FilePickerMode.Open, [".svg"]), path, accept));
        Inspector.TreatmentEditor.Host.ContextMenuProvider = PaletteContext;
        header = Fill("Title", r => headerArea = r);
        inputLayout = Fill("Input path", r => input.Bounds = r);
        outputLayout = Fill("Output path", r => output.Bounds = r);
        tabs = new(documents)
        {
            HeaderStyle = Ion.Tabs, ScrollBarStyle = Ion.TabScroll, DrawHeaderOverlay = Ion.DrawTabOverlay,
            ContentBackground = Ion.Viewport
        };
        tabs.SelectionChanged += SelectedChanged;
        tabs.PresentationFailed += (_, error) => Report("Tab presentation failed: " + error.Message, true);
        footer = Fill("Image information", r => footerArea = r);
        Host = new(new LayoutParticipant(Suggest, Arrange))
        {
            ContextFallbackProvider = (target, position) => target is CrystalTextEditor editor
                ? CrystalContextMenu.Text(editor, position,
                    renderer.GetFont(renderer.GetTypeface(Ion.Family), 14, false, false), Ion.ContextMenu)
                : null
        };
        Host.Bind(header, DrawHeader);
        Host.Bind(inputLayout, input.OnDraw, input, input);
        Host.Bind(outputLayout, output.OnDraw, output, output);
        Host.Bind(open);
        Host.Bind(save);
        Host.Bind(browseOpen); Host.Bind(browseSave);
        Host.Bind(filePicker.Layout,filePicker.OnDraw,filePicker,filePicker);
        Host.Bind(Inspector.Host);
        Host.Bind(tabs.Host);
        Host.Bind(discard);
        Host.Bind(keep);
        Host.Bind(footer, DrawFooter);
        Host.Bind(palette.Layout, palette.OnDraw, palette, palette);
        Host.Bind(svgSpecimens.Layout,svgSpecimens.OnDraw,svgSpecimens,svgSpecimens);
        Host.Bind(jsonPopup.Layout,jsonPopup.OnDraw,jsonPopup,jsonPopup);

        processing = new(workers);
        if (initialPath is not null)
        {
            input.Text = initialPath;
            Open();
        }
    }

    public CrystalLayoutHost Host { get; }
    event Action? ICrystalInvalidation.LayoutChanged { add { } remove { } }
    public event Action? RedrawRequested;

    private static readonly CrystalClipboardTextFormat PaletteMime = new("application/vnd.newage.palette+json", ["application/json", "text/plain"], ["application/json", "text/plain"]);
    private static readonly CrystalClipboardTextFormat PresetMime = new("application/vnd.newage.operation-preset+json", ["application/json", "text/plain"], ["application/json", "text/plain"]);

    internal void ShowJsonActions(bool treatment)
    {
        if(closePrompt)return;
        palette.Cancel();svgSpecimens.Cancel();
        jsonPopup.Show(treatment?"Palette · presets & interchange":"Operation presets", JsonRows(treatment));
    }

    private List<JsonObjectPopup.Row> JsonRows(bool treatment)
    {
        var rows=new List<JsonObjectPopup.Row>();
        if(treatment)
        {
            string[] names=["Ion","Moonlight","Ember","Metal","Prismatic Aura","Celestial Plasma"];
            for(int i=0;i<names.Length;i++)
            {
                var definition=TypesetOperation.Preset(i);
                rows.Add(new(names[i],()=>Exchange(()=>RestoreJson(true,NewLib.PaletteJson.Capture(definition),"Selected palette")),definition));
            }
        }
        string label=treatment?"palette":"operation preset";
        rows.Add(new("Load JSON file…",()=>jsonPopup.ShowFile("Load "+label+" · JSON path","Load",file=>Exchange(()=>RestoreJson(treatment,SemanticJsonFile.Read(file),"Loaded "+label)))));
        if(treatment||OperationPresetJson.Supported(Inspector.Selected))
        {
            rows.Add(new("Save JSON file…",()=>jsonPopup.ShowFile("Save "+label+" · new JSON path","Save",file=>Exchange(()=>
            {SemanticJsonFile.Save(file,CaptureJson(treatment));ShowStatus("Saved "+label+": "+file);}))));
            rows.Add(new("Copy JSON",()=>Exchange(()=>
            {
                var text=CaptureJson(treatment);
                var binding=services.GetClipboardText?.Invoke(treatment?PaletteMime:PresetMime);
                if(binding is not null)binding.Value=text;
                else if(services.WriteClipboard is {} write)write(text);
                else throw new InvalidOperationException("Clipboard is unavailable.");
                ShowStatus("Copied committed "+label+" JSON.");
            })) { CanExecute = () => services.GetClipboardText is not null || services.WriteClipboard is not null });
        }
        rows.Add(new("Paste JSON",()=>Exchange(()=>
        {
            var binding=services.GetClipboardText?.Invoke(treatment?PaletteMime:PresetMime);
            var text=binding is not null?binding.Value:services.ReadClipboard?.Invoke();
            if(text is null)throw new InvalidOperationException("No compatible clipboard text.");
            RestoreJson(treatment,text,"Pasted "+label);
        })) { CanExecute = () => CanPasteJson(treatment) });
        return rows;
    }

    private bool CanPasteJson(bool treatment)
    {
        var mime = treatment ? PaletteMime : PresetMime;
        return (services.GetClipboardText is not null || services.ReadClipboard is not null) &&
            (services.DiscoverClipboardFormats() is not { } formats ||
                formats.Contains(mime.Name) || formats.Contains("application/json") || CrystalContextMenu.HasPlainText(formats));
    }

    private CrystalContextRequest? PaletteContext(PointF? position)
    {
        if (closePrompt || Inspector.Selected is not TypesetOperation) return null;
        var document = SelectedDocument;
        bool Current() => !disposed && !closePrompt && Inspector.Selected is TypesetOperation &&
            ReferenceEquals(document, SelectedDocument);
        var actions = new List<CrystalContextAction> { new("Browse presets…", () => ShowJsonActions(true), Current) };
        // These are the same composer-owned actions as the visible browser, not competing restoration logic.
        foreach (var row in JsonRows(true).Where(row => row.Preview is null))
            actions.Add(new(row.Label, row.Action, () => Current() && row.CanExecute?.Invoke() != false));
        var host = Inspector.TreatmentEditor.Host;
        return CrystalContextMenu.Create(position ?? new PointF(0, host.Bounds.Height), "Palette", actions,
            renderer.GetFont(renderer.GetTypeface(Ion.Family), 14, false, false), Ion.ContextMenu)
            with { IsCurrent = Current };
    }

    // Formatting belongs to interchange presentation, not either semantic codec.
    internal string CaptureJson(bool treatment)=>JsonFormatting.Compact(
        treatment?Inspector.CapturePalette():Inspector.CapturePreset());

    internal bool RestoreJson(bool treatment,string json,string message)
    {
        if(Encoding.UTF8.GetByteCount(json)>SemanticJsonFile.MaximumBytes){Report("JSON exceeds the 4 MiB limit.",true);return false;}
        bool ok=treatment?Inspector.RestorePalette(json,out var error):Inspector.RestorePreset(json,out error);
        if(!ok){Report(error??"Invalid JSON.",true);return false;}
        ShowStatus(message+". Apply remains explicit.");return true;
    }

    private void Exchange(Action action)
    {
        try{action();}
        catch(Exception ex) when(ex is not OutOfMemoryException){Report("JSON interchange: "+ex.Message,true);}
    }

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
            WriteClipboardText = services.WriteClipboard,
            ClipboardTextAvailable = () => CrystalContextMenu.HasPlainText(services.DiscoverClipboardFormats())
        };
        if (services.ReadClipboard is not null) editor.RequestClipboardText = () =>
        {
            if (editor.IsFocused && services.ReadClipboard?.Invoke() is { } text)
                editor.Paste(editor.MultiLine ? text.Replace("\r\n","\n").Replace("\r","\n").Replace("\0","") : text.Replace("\r", "").Replace("\n", "").Replace("\0", ""));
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
        float remainder = Math.Max(0, size.Height - headerHeight - 2 * rowHeight - footerHeight);
        // Allocate the active inspector's requested height, preserving viewport space.
        // Small windows may compress the presentation rather than clipping its controls.
        bool sideTypeset=Inspector.IsTypeset && size.Width>=950;
        float inspectorWidth=sideTypeset?Math.Clamp(size.Width*.39f,395,560):size.Width;
        float inspectorHeight = Math.Min(Inspector.PreferredHeight(inspectorWidth),
            remainder * (Inspector.IsTypeset ? .83f : Inspector.IsResize ? .87f : Inspector.HasPreview ? .78f : .65f));
        float bodyHeight = sideTypeset?remainder:Math.Max(0, remainder-inspectorHeight);
        float y = 0;
        Add(header, 0, y, size.Width, headerHeight);
        y += headerHeight;
        Row(inputLayout, open.Layout, browseOpen.Layout);
        Row(outputLayout, save.Layout, browseSave.Layout);
        Add(Inspector.Host.Layout, 0, y, inspectorWidth, sideTypeset?Math.Min(remainder,Inspector.PreferredHeight(inspectorWidth)):inspectorHeight);
        if(!sideTypeset)y += inspectorHeight;
        // Always arrange the tab host, including a zero-size body, so offscreen headers withdraw.
        if (tabs.Host.Layout.Suggest((sideTypeset?size.Width-inspectorWidth:size.Width, bodyHeight)).FirstOrDefault() is { } tabPlan)
            slots.Add(new(tabPlan, (sideTypeset?inspectorWidth:0, y)));
        y += bodyHeight;
        if (pendingDiscard is not null || closePrompt)
        {
            float buttonWidth = Math.Min(95, size.Width / 4);
            Add(footer, 0, y, size.Width - 2 * buttonWidth, footerHeight);
            Add(discard.Layout, size.Width - 2 * buttonWidth, y, buttonWidth, footerHeight);
            Add(keep.Layout, size.Width - buttonWidth, y, buttonWidth, footerHeight);
        }
        else Add(footer, 0, y, size.Width, footerHeight);
        if (palette.Visible) Add(palette.Layout, 0, 0, size.Width, size.Height);
        if(svgSpecimens.Visible)Add(svgSpecimens.Layout,0,0,size.Width,size.Height);
        if(jsonPopup.Visible)Add(jsonPopup.Layout,0,0,size.Width,size.Height);
        if(filePicker.Visible)Add(filePicker.Layout,0,0,size.Width,size.Height);
        yield return new(owner, size, "CrystalImageLab", orientation, slots);

        void Row(ILayoutParticipant field, ILayoutParticipant button, ILayoutParticipant browse)
        {
            float buttonWidth = Math.Min(120, size.Width / 3);
            float browseWidth = Math.Min(78, size.Width / 4);
            float gap = Math.Min(8, size.Width / 10);
            float height = Math.Max(0, rowHeight - Math.Min(4, rowHeight / 4));
            Add(field, 0, y, Math.Max(0, size.Width - buttonWidth - browseWidth - 2*gap), height);
            Add(browse, size.Width-buttonWidth-browseWidth-gap, y, browseWidth, height);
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

    // One independent decode at a time. Publication and tab ownership remain on the UI thread.
    private readonly Queue<string> importQueue = new();
    private readonly List<string> importErrors = [];
    private Task<(ImageDocument? Document, string? Error)>? importWorker;
    private int importedCount;
    private bool discardImport;
    internal bool IsImporting => importWorker is not null || importQueue.Count != 0;

    internal void BrowseImage()
    {
        if (closePrompt) return;
        if (IsImporting) { CancelImport(); ShowStatus("Import cancelled; completed documents retained."); return; }
        palette.Cancel(); svgSpecimens.Cancel(); jsonPopup.Cancel();
        filePicker.ShowMany(new(FilePickerMode.Open, [".png", ".jpg", ".jpeg", ".webp", ".bmp", ".gif", ".ico", ".avif", ".heic", ".heif", ".wbmp"])
            { AllowMultiple = true }, input.Text, BeginImport);
        Host.InvalidateLayout(); RedrawRequested?.Invoke();
    }

    internal void BeginImport(IReadOnlyList<string> paths)
    {
        if (disposed || closePrompt || IsImporting || paths.Count == 0) return;
        importedCount = 0; importErrors.Clear(); discardImport = false;
        browseOpenLabel.Text = "Cancel";
        foreach (var path in paths) importQueue.Enqueue(path);
        StartNextImport();
    }

    private void StartNextImport()
    {
        if (!importQueue.TryDequeue(out var path)) return;
        ShowStatus("Importing " + Path.GetFileName(path) + "…");
        importWorker = Task.Run<(ImageDocument?, string?)>(() =>
        {
            try { return (ImageDocument.Open(path), null); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            { return (null, $"{Path.GetFileName(path)}: {error.Message}"); }
        });
    }

    private void PollImport()
    {
        if (importWorker is not { IsCompleted: true } worker) return;
        importWorker = null;
        if (discardImport)
        {
            _ = worker.Exception;
            browseOpenLabel.Text = "Browse";
            return;
        }
        if (worker.IsFaulted)
            importErrors.Add(worker.Exception!.GetBaseException().Message);
        else if (worker.Result.Document is { } document)
        {
            AddDocument(document); input.Text = document.SourcePath!; importedCount++;
        }
        else if (worker.Result.Error is { } error) importErrors.Add(error);
        if (importQueue.Count != 0) StartNextImport();
        else
        {
            browseOpenLabel.Text = "Browse";
            foreach (var error in importErrors) Console.Error.WriteLine("Image import: " + error);
            Report($"Imported {importedCount} image(s)." +
                (importErrors.Count == 0 ? "" : $" {importErrors.Count} failed: " + string.Join(" · ", importErrors)), importErrors.Count != 0);
        }
    }

    private void CancelImport()
    {
        importQueue.Clear();
        discardImport = true;
        // A synchronous codec call cannot be interrupted. Retain its identity until completion
        // to avoid starting concurrent decodes. Closing discards the eventual managed result.
        if (importWorker is { } worker && disposed)
        {
            _ = worker.ContinueWith(t => { _ = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
            importWorker = null;
        }
        if (importWorker is null) browseOpenLabel.Text = "Browse";
    }
    internal void BrowseExport() { if (SelectedDocument is not null) Browse(new(FilePickerMode.Save, [".png"], ".png"), output.Text, path => ExportSelected(path)); }
    private void Browse(FileSelectionOptions options,string path,Action<string> accept)
    {
        if(closePrompt)return;
        palette.Cancel();svgSpecimens.Cancel();jsonPopup.Cancel();
        filePicker.Show(options,path,accept);
        Host.InvalidateLayout();RedrawRequested?.Invoke();
    }

    private void Open() => OpenPath(input.Text.Trim());

    internal bool OpenPath(string path)
    {
        if (closePrompt) return false;
        try
        {
            var document = ImageDocument.Open(Path.GetFullPath(path));
            AddDocument(document);
            ShowStatus("Opened image. Edit the output path to export an 8-bit PNG.");
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Report("Open failed: " + e.Message, true);
            return false;
        }
    }

    private void AddDocument(ImageDocument document)
    {
        CancelDiscard();
        var tab = new DocumentTab(document, renderer, t => tabs.Select(t), CloseTab, CanDrag, Drag);
        documents.Add(tab);
        tabs.Select(tab);
    }

    internal bool ApplySelectedOperation()
    {
        if (closePrompt || processing.IsBusy || SelectedDocument is not { } source) return false;
        if (Inspector.ValidationError is { } error) { Report(error, true); return false; }
        try
        {
            var operation = Inspector.Selected;
            var execution = operation.Capture();
            if (!processing.TrySubmit(new(source, operation.Id, execution))) return false;
            if(operation is TypesetOperation)Inspector.SetTypesetDiagnostics(null);
            processingLabel = execution.Title + " on " + source.Title;
            Host.Cursor = orbit.Provider;
            UpdateInspector();
            ShowStatus("Processing " + processingLabel + "…");
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or ArithmeticException or IOException)
        {
            Report("Operation failed: " + ex.Message, true);
            return false;
        }
    }

    public void AfterIdle()
    {
        if (disposed) return;
        PollImport();
        if (palette.Visible) Host.FocusChild(palette);
        if(svgSpecimens.Visible)Host.FocusChild(svgSpecimens);
        if(jsonPopup.Visible)Host.FocusChild(jsonPopup);
        if(filePicker.Visible)Host.FocusChild(filePicker);
        if(processing.IsBusy) SchedulePreview();
        if (!processing.TryTake(out var completion)) { SchedulePreview(); return; }
        processingLabel = null;
        Host.Cursor = null;
        if (closeAuthorized)
        {
            // Explicit authorization includes the in-flight result. No cancellation implied.
            keep.Enabled = false;
            UpdateInspector();
            requestClose?.Invoke();
            return;
        }
        var done = completion!;
        if(done.Request.Preview is { } snapshot)
        {
            if(SelectedDocument==done.Request.Source && Inspector.Selected is TypesetOperation t && t.Settings==snapshot && !closePrompt)
            {
                ClearPreview();
                if(done.Error is not null) Report("Preview failed: "+done.Error.Message,true);
                else
                {
                    previewDocument=done.Request.Source;
                    previewDocument.Viewport.TypesetPreview=done.Image;
                    previewDocument.Viewport.TypesetPreviewShift=default; publishedPreview=snapshot;
                    Inspector.SetTypesetDiagnostics(done.Diagnostics);
                    ShowStatus("Editable Path Art preview • drag to position • Apply for full resolution");
                }
            }
            UpdateInspector();
            SchedulePreview();
            return;
        }
        if (done.Error is { } error) Report("Operation failed: " + error.Message, true);
        else
        {
            try
            {
                var document = ImageDocument.Generated(done.Image!, done.Request.Source, done.Request.Execution.Title, done.Request.OperationId);
                AddDocument(document);
                if(done.Request.OperationId=="typeset" && Inspector.Selected is TypesetOperation current)
                    suppressPreview=(document,current.Settings);
                if(done.Request.OperationId=="typeset" && Inspector.Selected is TypesetOperation)
                    Inspector.SetTypesetDiagnostics(done.Diagnostics);
                ShowStatus("Generated " + document.Title + ". Source unchanged.");
            }
            catch (Exception creationError) { Report("Could not create result document: " + creationError.Message, true); }
        }
        UpdateInspector();
    }

    private void ClearPreview()
    {
        if(previewDocument is not null)
        {
            previewDocument.Viewport.TypesetPreview=null;
            previewDocument.Viewport.TypesetPreviewShift=default;
            previewDocument=null;publishedPreview=null;RedrawRequested?.Invoke();
        }
    }
    // Immediate, approximate overlay translation during a drag. The worker
    // subsequently restores any newly exposed regions using the real field.
    private void ShiftPreview(ImageDocument doc,TypesetSettings desired)
    {
        if(previewDocument!=doc || publishedPreview is not {} shown)return;
        doc.Viewport.TypesetPreviewShift=new((float)(desired.X-shown.X),(float)(desired.Y-shown.Y));
        RedrawRequested?.Invoke();
    }
    private void SchedulePreview()
    {
        if(closePrompt || Inspector.Selected is not TypesetOperation typeset || SelectedDocument is not {} doc)
        { ClearPreview(); previewRequested=previewDesired=null; suppressPreview=null; return; }
        var desired=(doc,typeset.Settings);
        if(suppressPreview==desired)return;
        suppressPreview=null;
        if(previewDesired!=desired)
        {
            Inspector.SetTypesetDiagnostics(null);
            previewDesired=desired; previewChangedAt=Environment.TickCount64;
            if(previewDocument!=doc)ClearPreview();
            else if(PreviewReady){ShiftPreview(doc,desired.Item2);ShowStatus("Updating editable Path Art preview…");}
        }
        if(processing.IsBusy || previewRequested==desired || Environment.TickCount64-previewChangedAt<120)return;
        if(processing.TrySubmit(new(doc,typeset.Id,typeset.CapturePreview(desired.Item2),desired.Item2)))
        {
            previewRequested=desired; processingLabel="Path Art preview";
            Host.Cursor=orbit.Provider; UpdateInspector();
        }
    }

    private void UpdateInspector()
    {
        Inspector.SetContext(SelectedDocument, processing.IsBusy || closePrompt);
        open.Enabled = !closePrompt;
    }

    public bool OnCloseRequested()
    {
        if (disposed) return true;
        palette.Cancel();svgSpecimens.Cancel();jsonPopup.Cancel();filePicker.Cancel();
        CancelImport();
        if (closeAuthorized) return !processing.IsBusy;
        if (!processing.IsBusy && !Documents.Any(d => d.IsModified)) return true;
        if (!closePrompt)
        {
            CancelDiscard();
            closePrompt = true;
            Host.InvalidateLayout();
            UpdateInspector();
            Report("Close ImageLab and discard unsaved floating-point documents?", true);
        }
        return false;
    }

    internal void ConfirmClose()
    {
        if (!closePrompt || closeAuthorized) return;
        closeAuthorized = true;
        discard.Enabled = false;
        if (processing.IsBusy)
            Report("Waiting for computation to finish before closing. Keep to stay open.", true);
        else { keep.Enabled = false; requestClose?.Invoke(); }
    }

    internal void KeepOpen()
    {
        if (closeAuthorized && !processing.IsBusy) return;
        closePrompt = closeAuthorized = false;
        discard.Enabled = true;
        Host.InvalidateLayout();
        UpdateInspector();
        ShowStatus("Kept all documents.");
    }

    internal void SelectDocument(ImageDocument document) =>
        tabs.Select(documents.Items.Cast<DocumentTab>().Single(t => ReferenceEquals(t.Document, document)));

    internal void CloseDocument(ImageDocument document) =>
        CloseTab(documents.Items.Cast<DocumentTab>().Single(t => ReferenceEquals(t.Document, document)));

    private void CloseTab(DocumentTab tab)
    {
        if (closePrompt) return;
        if (tab.Document.IsModified)
        {
            pendingDiscard = tab;
            Host.InvalidateLayout();
            Report("Discard unsaved floating-point document?", true);
            return;
        }
        RemoveTab(tab);
    }

    internal void ConfirmDiscard()
    {
        if (pendingDiscard is not { } tab) return;
        CancelDiscard();
        RemoveTab(tab);
    }

    internal void CancelDiscard()
    {
        if (pendingDiscard is null) return;
        pendingDiscard = null;
        Host.InvalidateLayout();
        ShowStatus("Kept document.");
    }

    private void RemoveTab(DocumentTab tab)
    {
        if (ReferenceEquals(tab, pendingDiscard)) CancelDiscard();
        Inspector.DocumentClosed(tab.Document);
        documents.Remove(tab);
        ShowStatus(SelectedDocument is null ? "No documents. Open an image to begin." : "Closed " + tab.Document.Title);
    }

    private void SelectedChanged()
    {
        palette.Cancel();svgSpecimens.Cancel();jsonPopup.Cancel();filePicker.Cancel();
        Inspector.SetTypesetDiagnostics(null);
        ClearPreview(); previewRequested=previewDesired=null;
        CancelDiscard();
        if (previousDocument is { } old) old.ExportPath = output.Text;
        previousDocument = SelectedDocument;
        output.Text = previousDocument?.ExportPath ?? "";
        save.Enabled = browseSave.Enabled = previousDocument is not null;
        UpdateInspector();
        ShowStatus(previousDocument is null ? "Open an image to begin." : "Selected " + previousDocument.Title);
    }

    internal bool ExportSelected(string path)
    {
        if (SelectedDocument is not { } document) return false;
        try
        {
            output.Text = path;
            document.ExportPath = path;
            document.Export();
            ShowStatus("Saved PNG: " + Path.GetFullPath(path.Trim()));
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Report("Save failed: " + e.Message, true);
            return false;
        }
    }

    private void Save() => ExportSelected(output.Text);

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
        DrawText(canvas, headerArea, processingLabel is null ? "ION  /  Floating-point image workspace" : "PROCESSING  /  " + processingLabel, 12, processingLabel is null ? Ion.Secondary : Ion.Cyan, 44);
    }

    private void DrawFooter(SKCanvas canvas)
    {
        var document = SelectedDocument;
        string info = document is null ? "No image loaded" :
            $"{document.Title}  |  {document.Image.Width} × {document.Image.Height}  |  {document.Image.PixelFormat}  |  straight alpha";
        if (closePrompt)
        {
            DrawText(canvas, footerArea, closeAuthorized ? "Waiting for processing before closing…" : "Discard all unsaved documents and close?", 14, Ion.Amber, 21);
            DrawText(canvas, footerArea, "Keep preserves documents; PNG is not a float checkpoint.", 13, Ion.Amber, 43);
        }
        else if (pendingDiscard is { } pending)
        {
            DrawText(canvas, footerArea, "Discard: " + pending.Document.Title, 14, Ion.Amber, 21);
            DrawText(canvas, footerArea, "PNG export is not a float checkpoint. Confirm discard or keep.", 13, Ion.Amber, 43);
        }
        else
        {
            DrawText(canvas, footerArea, info, 14, document?.IsModified == true ? Ion.Amber : Ion.Violet, 21);
            DrawText(canvas, footerArea, status, 13, failure ? Ion.Amber : Ion.Secondary, 43);
        }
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
        if(filePicker.Visible)
        {
            if(!key.OtherModifiers)
            {
                int pickerCode = (int)key.Key;
                bool printableKey = !OperatingSystem.IsWindows() && (pickerCode & unchecked((int)0xff000000)) == 0x01000000;
                if(printableKey) pickerCode &= 0x00ffffff;
                if(filePicker.TextFocused && !key.Control && (printableKey || (OperatingSystem.IsWindows() ? pickerCode < 0xfe00 : pickerCode <= 0xff)) &&
                    Rune.TryCreate(pickerCode, out var printable) && !Rune.IsControl(printable))
                    filePicker.TextInput(printable.ToString());
                else filePicker.KeyDown(key.Key,key.Shift,key.Control);
            }
            return true;
        }
        if(jsonPopup.Visible){if(!key.OtherModifiers){jsonPopup.SetFocus(true);jsonPopup.KeyDown(key.Key,key.Shift,key.Control);}return true;}
        if(svgSpecimens.Visible){if(!key.OtherModifiers){svgSpecimens.SetFocus(true);svgSpecimens.KeyDown(key.Key,key.Shift,key.Control);}return true;}
        if (palette.Visible) { if (!key.OtherModifiers) { palette.SetFocus(true); palette.KeyDown(key.Key, key.Shift, key.Control); } return true; }
        if (key.OtherModifiers) return false;
        if (key.Key == KeyCode.Escape && closePrompt) { KeepOpen(); return true; }
        if (key.Control)
        {
            if (key.Key == KeyCode.Tab) return tabs.SelectRelative(key.Shift ? -1 : 1);
            if ((int)key.Key is 'w' or 'W' or 23 && SelectedDocument is { } document)
            { CloseDocument(document); return true; }
            return false;
        }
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
        return Inspector.TextInput(rune.ToString());
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        CancelImport();
        processing.Dispose();
        ClearPreview();
        Host.Dispose();
        palette.Dispose();svgSpecimens.Dispose();jsonPopup.Dispose();filePicker.Dispose();
        browseOpen.Dispose();browseSave.Dispose();browseOpenLabel.Dispose();browseSaveLabel.Dispose();
        orbit.Dispose();
        Inspector.Dispose();
        discard.Dispose();
        keep.Dispose();
        discardLabel.Dispose();
        keepLabel.Dispose();
        pendingDiscard = null;
        tabs.SelectionChanged -= SelectedChanged;
        tabs.Dispose();
        documents.Clear();
        previousDocument = null;
        open.Dispose();
        save.Dispose();
        openLabel.Dispose();
        saveLabel.Dispose();
        input.Dispose();
        output.Dispose();
        foreach (var typeface in renderer.TypefaceCache.Values.Distinct()) typeface.Dispose();
        renderer.TypefaceCache.Clear();
    }
}
