using System.Drawing;
using System.Text;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using NewLib;
using JWCEssentials.net.FileSystems;
using NewLib_Crystal;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Action rows and a separate, compact file-path presentation. The composer supplies
/// semantic actions; neither JSON nor file IO belongs to the popup.</summary>
internal sealed class JsonObjectPopup : ICrystalSkia, ICrystalInteractionTarget, ICrystalInvalidation, IDisposable, ICrystalContextTarget
{
    internal sealed record Row(string Label,Action Action,PaletteDefinition? Preview=null)
    {
        internal Func<bool>? CanExecute { get; init; }
    }
    private readonly AnsiSkiaRenderer renderer;
    private readonly CrystalPopupHost popup=new(){BackdropColor=Color.FromArgb(176,0,0,0),BorderColor=Color.Cyan};
    private readonly CrystalListSource rows=new();
    private readonly CrystalList list;
    private readonly CrystalListSelection selection=new();
    private readonly Dictionary<ICrystalListSelectable,Action> actions=new();
    private readonly CrystalTextEditor path;
    private readonly CrystalLayoutHost fileHost;
    private readonly CrystalText fileLabel, browseLabel;
    private readonly CrystalButton fileButton, browseButton;
    private readonly Action<FilePickerMode,string,Action<string>>? browse;
    private Action? chosen;
    private Action<string>? fileAction;
    private string title="";
    private RectangleF bounds;
    private bool fileMode;
    public bool Visible=>popup.IsVisible;
    public bool AcceptsInput=>Visible;
    public ILayoutParticipant Layout{get;}
    public event Action? LayoutChanged;
    public event Action? RedrawRequested;

    internal JsonObjectPopup(AnsiSkiaRenderer renderer,Func<CrystalTextEditor> createEditor, Action<FilePickerMode,string,Action<string>>? browse = null)
    {
        this.renderer=renderer;this.browse=browse;
        list=new(rows){Selection=selection,Style=CrystalListStyle.Default with{Background=Ion.Graphite,Border=Ion.Cyan,Current=Ion.Cyan,Hover=Ion.Border}};
        selection.SelectionChanged+=()=>chosen=selection.Selections.FirstOrDefault() is {} item?actions[item]:null;
        list.RedrawRequested+=Redraw;
        path=createEditor();
        fileLabel=new("Open",renderer);
        fileButton=new(fileLabel){Style=Ion.Button};
        fileButton.Activated+=_=>SubmitFile();
        browseLabel=new("Browse",renderer);browseButton=new(browseLabel){Style=Ion.Button};
        browseButton.Activated+=_=>BrowseFile();
        var pathLayout=new LayoutParticipant((o,s,_)=>[new(o,s,"JSON path")],
            (p,at)=>path.Bounds=new(at.X,at.Y,p.Size.Width,p.Size.Height));
        fileHost=new(new LayoutParticipant((o,s,orientation)=>
        {
            var slots=new List<LayoutSlot>();
            float h=Math.Min(36,s.Height/2);
            if(pathLayout.Suggest((s.Width,h)).FirstOrDefault() is {} p)slots.Add(new(p,(0,0)));
            if(fileButton.Layout.Suggest((s.Width*.5f,h)).FirstOrDefault() is {} b)slots.Add(new(b,(0,h+2)));
            if(browseButton.Layout.Suggest((s.Width*.5f,h)).FirstOrDefault() is {} browsePlan)slots.Add(new(browsePlan,(s.Width*.5f,h+2)));
            return [new(o,s,"JSON file",orientation,slots)];
        },(p,at)=>{foreach(var slot in p.Children)slot.Proposition.Participant.Arrange(slot.Proposition,
            (at.X+slot.Offset.X,at.Y+slot.Offset.Y));})){Background=Ion.Graphite,Padding=new(5,5)};
        fileHost.Bind(pathLayout,path.OnDraw,path,path);fileHost.Bind(fileButton);fileHost.Bind(browseButton);
        fileHost.RedrawRequested+=Redraw;
        popup.Closed+=_=>{chosen=null;fileAction=null;LayoutChanged?.Invoke();Redraw();};
        Layout=new LayoutParticipant((o,s,_)=>[new(o,s,"Object actions popup")],
            (p,at)=>Bounds=new(at.X,at.Y,p.Size.Width,p.Size.Height));
    }

    internal void Show(string title,IEnumerable<Row> choices)
    {
        Cancel();fileMode=false;this.title=title;
        selection.ClearSelection();chosen=null;rows.Clear();actions.Clear();
        foreach(var row in choices)
        {
            RectangleF area=default;
            var part=new LayoutParticipant((o,s,_)=>[new(o,s,row.Label)],(p,at)=>area=new(at.X,at.Y,p.Size.Width,p.Size.Height));
            var item=CrystalListItem.BorrowSelectable(LayoutFulfillment.FixedHeight(row.Preview is null?34:57),()=>true,
                new CrystalPresentation(part,c=>DrawRow(c,area,row)));
            actions.Add(item,row.Action);rows.Add(item);
        }
        list.Bounds=new(0,0,440,390);
        popup.Show(list,WindowBounds);Fit();LayoutChanged?.Invoke();Redraw();
    }

    internal void ShowFile(string title,string action,Action<string> accept)
    {
        Cancel();fileMode=true;this.title=title;fileAction=accept;fileLabel.Text=action;
        path.Text="";
        var plan=fileHost.Layout.Suggest((420,88)).Single();fileHost.Layout.Arrange(plan,(0,0));
        popup.Show(fileHost,WindowBounds);Fit();popup.SetFocus(true);fileHost.FocusChild(path);
        LayoutChanged?.Invoke();Redraw();
    }
    private RectangleF WindowBounds=>bounds.Width>0&&bounds.Height>0?bounds:new(0,0,640,480);
    private void Fit()
    {
        if(!Visible)return;
        var available=WindowBounds;
        float w=Math.Min(440,available.Width*.88f),h=Math.Min(fileMode?92:390,available.Height*.8f);
        var area=new RectangleF(available.X+(available.Width-w)/2,available.Y+(available.Height-h)/2,w,h);
        popup.SetLayout(available,area);
        if(fileMode)
        {
            var plan=fileHost.Layout.Suggest((area.Width,area.Height)).Single();
            fileHost.Layout.Arrange(plan,(area.X,area.Y));popup.RefreshInteraction();
        }
    }
    public RectangleF Bounds{get=>bounds;set{bounds=value;Fit();}}
    public void Cancel()=>popup.Cancel();
    private void Finish()
    {
        if(!Visible||fileMode||chosen is not {} action)return;
        popup.Accept();action();
    }
    internal void BrowseFile() { if(Visible && fileMode && fileAction is {} action) browse?.Invoke(fileLabel.Text=="Save"?FilePickerMode.Save:FilePickerMode.Open,path.Text,action); }
    internal void SubmitFile()
    {
        if(!Visible||!fileMode||fileAction is not {} action)return;
        string value=path.Text.Trim();
        if(value.Length==0)return;
        popup.Accept();action(value);
    }
    private void DrawRow(SKCanvas canvas,RectangleF area,Row row)
    {
        using var paint=new SKPaint{Color=Ion.Foreground,IsAntialias=true};
        using var font=new SKFont(renderer.GetTypeface(renderer.FontFamily),13);
        canvas.DrawText(row.Label,area.Left+8,area.Top+17,font,paint);
        if(row.Preview is {} value)
            PaletteStrip.Draw(canvas,new(area.Left+8,area.Top+23,area.Right-8,area.Bottom-6),value,Ion.Cyan);
    }
    public void OnDraw(SKCanvas canvas)
    {
        if(!Visible)return;
        popup.OnDraw(canvas);
        using var font=new SKFont(renderer.GetTypeface(renderer.FontFamily),13);
        using var paint=new SKPaint{Color=Ion.Cyan,IsAntialias=true};
        canvas.DrawText(title,popup.Bounds.Left,popup.Bounds.Top-6,font,paint);
    }
    private PointF Absolute(PointF p)=>new(p.X+bounds.X,p.Y+bounds.Y);
    public CrystalContextRequest? GetContextRequest(PointF? position) => ResolveContext(position, null).Request;
    public CrystalContextResolution ResolveContext(PointF? position, CrystalContextFallback? fallback)
    {
        if (!Visible || !fileMode) return default;
        PointF? local = position is { } p ? new(p.X + bounds.X - popup.Bounds.X, p.Y + bounds.Y - popup.Bounds.Y) : null;
        var result = popup.ResolveContext(local, fallback);
        if (result.Request is not { } request || result.Declined) return result;
        return new(request with { Anchor = new(request.Anchor.X + popup.Bounds.X - bounds.X,
            request.Anchor.Y + popup.Bounds.Y - bounds.Y) });
    }
    public void PointerDown(PointF p,CrystalMouseButton button)
    {
        var point=Absolute(p);
        if(!popup.Bounds.Contains(point)&&button==CrystalMouseButton.Left){Cancel();return;}
        popup.PointerDown(point,button);Finish();
    }
    public void PointerMove(PointF p)=>popup.PointerMove(Absolute(p));
    public void PointerUp(PointF p,CrystalMouseButton button){popup.PointerUp(Absolute(p),button);Finish();}
    public void SetFocus(bool focus)=>popup.SetFocus(focus);
    public void CancelPointerCapture()=>((ICrystalInteractionTarget)popup).CancelPointerCapture();
    public void KeyDown(KeyCode key,bool shift,bool control)
    {
        if(fileMode&&key==KeyCode.Tab&&!control){fileHost.MoveFocus(shift,true);return;}
        if(fileMode&&key is KeyCode.Enter or KeyCode.KP_Enter){SubmitFile();return;}
        if(control&&(int)key is >= 'A' and <= 'Z')key=(KeyCode)((int)key+'a'-'A');
        bool editingFile = fileMode;
        popup.KeyDown(!fileMode&&key==KeyCode.Enter?KeyCode.Space:key,shift,control);Finish();
        // A command-list activation may open a file editor; the activating key
        // belongs to the old presentation and must not become its first character.
        if(editingFile&&fileMode&&Visible&&!control&&path.IsFocused)
        {
            int code=(int)key;
            if(!OperatingSystem.IsWindows()&&(code&unchecked((int)0xff000000))==0x01000000)code&=0x00ffffff;
            else if(OperatingSystem.IsWindows()?code>=0xfe00:code>0xff)return;
            if(Rune.TryCreate(code,out var rune)&&!Rune.IsControl(rune)&&code is not (0x2028 or 0x2029))path.TextInput(rune.ToString());
        }
    }
    public void TextInput(string text)=>popup.TextInput(text);
    public void OnIdle(double time)=>popup.OnIdle(time);
    private void Redraw()=>RedrawRequested?.Invoke();
    public void Dispose()
    {
        Cancel();list.RedrawRequested-=Redraw;fileHost.RedrawRequested-=Redraw;
        list.Dispose();fileHost.Dispose();path.Dispose();fileButton.Dispose();fileLabel.Dispose();browseButton.Dispose();browseLabel.Dispose();
    }
}
