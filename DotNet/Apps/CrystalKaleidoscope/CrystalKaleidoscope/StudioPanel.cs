using System.Diagnostics;
using System.Drawing;
using System.Text;
using CrystalCatalystLibrary.net;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using NewLib_Crystal;
using SkiaSharp;

namespace CrystalKaleidoscope;

internal sealed class StudioPanel : ICrystalPanel
{
    private readonly AnsiSkiaRenderer renderer = new() { FontSize=15, FontFamily=OperatingSystem.IsWindows()?"Segoe UI":"DejaVu Sans" };
    private readonly List<IDisposable> resources = [];
    private readonly List<ICrystalParameterEditor> editors = [];
    private readonly CrystalTabSource tabSource = new();
    private readonly CrystalTabs tabs;
    private readonly NamedColorPalette palette;
    private readonly ArtworkView artwork;
    private readonly CrystalButton[] buttons;
    private readonly CrystalText playText;
    private readonly LayoutParticipant chrome, preview;
    private RectangleF chromeBounds, previewBounds;
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private double lastTick;
    private bool artOnly, disposed;
    private string status = "Drag the reflections · F11 for artwork only";
    internal Studio Studio { get; } = new();
    internal ArtworkView Artwork => artwork;
    internal bool ArtOnly => artOnly;
    public CrystalLayoutHost Host { get; }
    public event Action? RedrawRequested;
    public event Action? LayoutChanged { add {} remove {} }

    internal StudioPanel(CrystalPanelServices services)
    {
        Host = new(new LayoutParticipant(Suggest,Arrange)){Background=StudioStyle.Ink};
        chrome=StudioStyle.Fill("Studio chrome",r=>chromeBounds=r);
        Host.Bind(chrome,DrawChrome);
        artwork=new(Studio);
        Host.Bind(artwork.Layout,artwork.OnDraw,artwork,artwork);
        preview=StudioStyle.Fill("Source preview",r=>previewBounds=r);
        Host.Bind(preview,DrawPreview);
        palette=new(renderer,CrystalListStyle.Default with {Background=StudioStyle.Panel,Border=StudioStyle.Border,
            Current=StudioStyle.Accent,Chosen=StudioStyle.Violet},StudioStyle.Text);
        Host.Bind(palette.Layout,palette.OnDraw,palette,palette);
        playText=new("Pause",renderer); resources.Add(playText);
        buttons=[Button(playText,TogglePlay),Button("Regenerate",Regenerate),Button("Reset motion",ResetMotion),
            Button("Capture PNG",Capture),Button("Artwork only",TogglePresentation)];
        var options=new CrystalParameterEditorOptions(()=>
        {
            var field=new CrystalTextEditor(RectangleF.Empty,renderer){Padding=new(4,1),
                BackgroundColor=StudioStyle.ToColor(StudioStyle.Ink),TextColor=StudioStyle.ToColor(StudioStyle.Text),
                AccentColor=StudioStyle.ToColor(StudioStyle.Accent),WriteClipboardText=services.WriteClipboard};
            field.RequestClipboardText=()=>{if(field.IsFocused && services.ReadClipboard?.Invoke() is {} text)field.Paste(text);};
            return field;
        },renderer){ButtonStyle=StudioStyle.Button,SliderStyle=StudioStyle.Slider};
        var catalog=new CrystalParameterEditors(options);
        catalog.Register<int>(p=>new CrystalTextParameterEditor(p,options,step:1),"stepper");
        catalog.Register<rgba_f>(p=>new ColorParameterEditor(p,renderer,options.CreateTextEditor,palette.Show,
            new ColorEditorStyle{Accent=StudioStyle.Accent,Alpha=StudioStyle.Violet,Border=StudioStyle.Border,
                Extended=StudioStyle.Muted,GlyphBackground=StudioStyle.Ink,Button=StudioStyle.Button}));
        catalog.Register<OpticalSettings>(p=>new CompoundEditor<OpticalSettings>(p,renderer,e=>
        {
            e.Slider("Mirror pairs",1,16,s=>s.MirrorPairs,(s,v)=>s with {MirrorPairs=(int)MathF.Round(v)},"0");
            e.Slider("Magnification",.25f,5,s=>s.Magnification,(s,v)=>s with {Magnification=v});
            e.Slider("Aperture turns",-1,1,s=>s.ApertureTurns,(s,v)=>s with {ApertureTurns=v});
            e.Slider("Source turns",-1,1,s=>s.SourceTurns,(s,v)=>s with {SourceTurns=v});
        }));
        catalog.Register<MotionSettings>(p=>new CompoundEditor<MotionSettings>(p,renderer,e=>
        {
            e.Choice("Automatic",s=>s.Automatic,(s,v)=>s with {Automatic=v},[false,true]);
            e.Slider("Glide seconds",.25f,30,s=>s.Duration,(s,v)=>s with {Duration=v});
            e.Slider("Reach",0,1,s=>s.Radius,(s,v)=>s with {Radius=v});
            e.Slider("Turns / sec",-.1f,.1f,s=>s.RotationPerSecond,(s,v)=>s with {RotationPerSecond=v},"0.000");
        }));
        catalog.Register<ShapeSettings>(p=>new CompoundEditor<ShapeSettings>(p,renderer,e=>
        {
            e.Choice("Forms",s=>s.Kind,(s,v)=>s with {Kind=v},Enum.GetValues<ShapeKind>());
            e.Slider("Population",8,96,s=>s.Population,(s,v)=>s with {Population=(int)MathF.Round(v)},"0");
            e.Slider("Shape size",.04f,.48f,s=>s.Size,(s,v)=>s with {Size=v});
        }));
        catalog.Register<PatternSettings>(p=>new CompoundEditor<PatternSettings>(p,renderer,e=>
        {
            e.Choice("Treatment",s=>s.Treatment,(s,v)=>s with {Treatment=v},Enum.GetValues<Treatment>());
            e.Slider("Density",2,24,s=>s.Density,(s,v)=>s with {Density=(int)MathF.Round(v)},"0");
            e.Slider("Outline",.004f,.08f,s=>s.Outline,(s,v)=>s with {Outline=v},"0.000");
        }));
        catalog.Register<LifecycleSettings>(p=>new CompoundEditor<LifecycleSettings>(p,renderer,e=>
        {
            e.Slider("Birth (s)",.25f,20,s=>s.Birth,(s,v)=>s with {Birth=v});
            e.Slider("Residence (s)",.25f,60,s=>s.Residence,(s,v)=>s with {Residence=v});
            e.Slider("Decay (s)",.25f,30,s=>s.Decay,(s,v)=>s with {Decay=v});
        }));
        catalog.Register<ColorSettings>(p=>new CompoundEditor<ColorSettings>(p,renderer,e=>
        {
            e.Choice("Adjust output",s=>s.Enabled,(s,v)=>s with {Enabled=v},[false,true]);
            e.Slider("Hue turns",-1,1,s=>s.Hue,(s,v)=>s with {Hue=v});
            e.Slider("Saturation",0,2,s=>s.Saturation,(s,v)=>s with {Saturation=v});
        }));
        ICrystalParameterEditorSource source=catalog;
        var settings=Studio.Settings;
        AddPage("Optics",source,(settings.Optics,null,4,"Radial reflection"));
        AddPage("Motion",source,(settings.Motion,null,4,"Living motion"));
        AddPage("Shapes",source,(settings.Shapes,null,3,"Source forms"),
            (settings.Patterns,null,3,"Pattern treatment"),(settings.Life,null,3,"Lifetime · new shapes"));
        AddPage("Palette",source,(settings.Palette,null,1,"Source palette"),
            (settings.Custom,null,5,"Custom tint · select Custom"),(settings.Seed,"stepper",1,"Seed · regenerate"));
        AddPage("Grade",source,(settings.Color,null,3,"Non-destructive grade"),
            (settings.Multiplier,null,5,"RGB multiplier · alpha unused"));
        tabs=new(tabSource)
        {
            HeaderExtent=30,HeaderStyle=CrystalListStyle.Default with {Background=StudioStyle.Ink,
                Border=StudioStyle.Border,Current=StudioStyle.Accent,Chosen=StudioStyle.Violet,Padding=new(2,2)},
            ContentBackground=StudioStyle.Panel
        };
        tabs.SelectionChanged+=()=>{palette.Cancel(); RedrawRequested?.Invoke();};
        Host.Bind(tabs.Host);
        // The palette must be the last active binding in the plan when visible.
        settings.Optics.ValueChanged+=OpticalChanged;
        foreach(var e in editors)
        {
            e.Parameter.ValueChanged+=ParameterChanged;
            e.ValidationChanged+=Redraw;
        }
    }

    private CrystalButton Button(string name,Action action)
    {
        var text=new CrystalText(name,renderer); resources.Add(text);
        return Button(text,action);
    }
    private CrystalButton Button(CrystalText text,Action action)
    {
        var button=new CrystalButton(text){Style=StudioStyle.Button,Cursor=new StandardCrystalCursor(CrystalCursor.Hand)};
        resources.Add(button);button.Activated+=_=>action();Host.Bind(button);return button;
    }
    private void AddPage(string name,ICrystalParameterEditorSource source,
        params (IParameter Parameter,string? Offering,int Rows,string Label)[] groups)
    {
        var content=new List<(ILayoutParticipant Label,ILayoutParticipant Control,int Rows)>();
        var page=new CrystalLayoutHost(new LayoutParticipant((o,s,orientation)=>
        {
            var slots=new List<LayoutSlot>();
            float row=Math.Min(32,Math.Max(0,s.Height-8)/(groups.Sum(g=>g.Rows+1)));
            float y=4;
            foreach(var group in content)
            {
                StudioStyle.Add(slots,group.Label,8,y,s.Width-16,row); y+=row;
                StudioStyle.Add(slots,group.Control,8,y,s.Width-16,row*group.Rows); y+=row*group.Rows;
            }
            return [new(o,s,name,orientation,slots)];
        },StudioStyle.Arrange)){Background=StudioStyle.Panel};
        resources.Add(page);
        foreach(var group in groups)
        {
            var editor=source.Create(group.Parameter,group.Offering);
            editors.Add(editor);
            RectangleF area=default;
            var label=StudioStyle.Fill(group.Label,r=>area=r);
            page.Bind(label,c=>StudioStyle.DrawText(c,renderer,area,group.Label,StudioStyle.Gold,14));
            page.Bind(editor.Host);
            content.Add((label,editor.Host.Layout,group.Rows));
        }
        var header=new CrystalText(name,renderer); resources.Add(header);
        tabSource.Add(CrystalTabItem.Borrow(LayoutFulfillment.FixedSize((65,28)),
            new CrystalPresentation(header.Layout,header.Draw,null,header),new(page.Layout,page.OnDraw,page,page)));
    }

    private void OpticalChanged(IParameter _) { artwork.OpticsChanged(); Redraw(); }
    private void ParameterChanged(IParameter _) => Redraw();
    private void Redraw()=>RedrawRequested?.Invoke();
    internal void TogglePlay()
    {
        Studio.Playing=!Studio.Playing;playText.Text=Studio.Playing?"Pause":"Play";
        lastTick=clock.Elapsed.TotalSeconds; Redraw();
    }
    internal void TogglePresentation()
    {
        palette.Cancel(); artOnly=!artOnly; Host.InvalidateLayout(); Redraw();
    }
    private void Regenerate()
    {
        Studio.Settings.Seed.Value=Studio.Settings.Seed.Value==int.MaxValue?0:Studio.Settings.Seed.Value+1;
        status=$"Composition {Studio.Settings.Seed.Value}";Redraw();
    }
    private void ResetMotion()
    {
        Studio.ResetMotion();status="Motion reset · source preserved";Redraw();
    }
    private void Capture()
    {
        string path=Path.GetFullPath($"CrystalKaleidoscope-{DateTime.Now:yyyyMMdd-HHmmss-fff}.png");
        try
        {
            Studio.Capture(path,(int)artwork.Bounds.Width,(int)artwork.Bounds.Height);
            status=$"Saved {path}";
            Console.WriteLine(status);
        }
        catch(Exception ex){status="Capture failed: "+ex.Message;}
        Redraw();
    }
    public void ShowStatus(string message){status=message;Redraw();}
    public void AfterIdle()
    {
        double now=clock.Elapsed.TotalSeconds,dt=now-lastTick;
        if(dt>=1.0/30)
        {
            lastTick=now;
            if(Studio.Playing){Studio.Advance(Math.Min(dt,.25));Redraw();}
            else if(Host.FocusedLeaf is CrystalTextEditor) Redraw();
        }
    }
    internal bool Handle(CrystalPanelKey key)
    {
        if(key.Key==KeyCode.Escape && palette.Visible){palette.Cancel();return true;}
        if(key.Key==KeyCode.F11 || key.Key==KeyCode.Escape && artOnly){TogglePresentation();return true;}
        if(key.Control && !key.OtherModifiers && key.Key==KeyCode.S){Capture();return true;}
        if(Host.FocusedLeaf is not CrystalTextEditor field || field.IsReadOnly)
        {
            if(key.Key==KeyCode.Space && ReferenceEquals(Host.FocusedLeaf,artwork)){TogglePlay();return true;}
            return false;
        }
        if(key.Control||key.OtherModifiers)return false;
        int code=(int)key.Key;
        if(key.Key is >=KeyCode.KP_0 and <=KeyCode.KP_9)code='0'+code-(int)KeyCode.KP_0;
        else if(key.Key==KeyCode.KP_Decimal)code='.';
        else if(key.Key==KeyCode.KP_Subtract)code='-';
        else if(key.Key==KeyCode.KP_Add)code='+';
        else if(!OperatingSystem.IsWindows()&&(code&unchecked((int)0xff000000))==0x01000000)code&=0xffffff;
        else if(OperatingSystem.IsWindows()?code>=0xfe00:code>0xff)return false;
        if(!Rune.TryCreate(code,out var rune)||Rune.IsControl(rune))return false;
        field.TextInput(rune.ToString());return true;
    }

    private IEnumerable<LayoutProposition> Suggest(LayoutParticipant owner,(float Width,float Height) size,LayoutOrientation orientation)
    {
        var slots=new List<LayoutSlot>();
        float w=size.Width,h=size.Height;
        if(artOnly)
        {
            StudioStyle.Add(slots,artwork.Layout,0,0,w,h);
            return [new(owner,size,"Artwork presentation",orientation,slots)];
        }
        StudioStyle.Add(slots,chrome,0,0,w,h);
        float top=Math.Min(78,h*.32f), bottom=Math.Min(28,h*.12f);
        float buttonWidth=Math.Min(146,Math.Max(0,(w-16)/buttons.Length));
        for(int i=0;i<buttons.Length;i++)StudioStyle.Add(slots,buttons[i].Layout,8+i*buttonWidth,top*.51f,buttonWidth-3,top*.45f);
        bool wide=w>=760;
        float dock=wide?Math.Min(365,w*.39f):w;
        float workH=Math.Max(0,h-top-bottom);
        float artW=wide?w-dock-16:w-16;
        float artH=wide?workH-8:workH*.48f;
        StudioStyle.Add(slots,artwork.Layout,8,top,artW,artH);
        float dockX=wide?w-dock:8, dockY=wide?top:top+artH+6;
        float dockH=wide?workH:Math.Max(0,workH-artH-6);
        float previewHeight=wide&&dockH>400?Math.Min(165,dockH*.25f):0;
        StudioStyle.Add(slots,tabs.Host.Layout,dockX,dockY,dock-8,dockH-previewHeight);
        StudioStyle.Add(slots,preview,dockX,dockY+dockH-previewHeight,dock-8,previewHeight);
        if(palette.Visible)StudioStyle.Add(slots,palette.Layout,0,0,w,h);
        return [new(owner,size,"Kaleidoscope studio",orientation,slots)];
    }
    private void Arrange(LayoutProposition plan,(float X,float Y) at)
    {
        StudioStyle.Arrange(plan,at);
    }
    private void DrawChrome(SKCanvas canvas)
    {
        var r=chromeBounds;
        using var paint=new SKPaint{Color=StudioStyle.Panel};
        canvas.DrawRect(new SKRect(r.Left,r.Top,r.Right,r.Top+Math.Min(76,r.Height)),paint);
        StudioStyle.DrawText(canvas,renderer,new(r.Left+9,r.Top,r.Width-18,Math.Min(39,r.Height)),
            "CrystalKaleidoscope  /  Studio",StudioStyle.Accent,23);
        string info=$"{Studio.Settings.Optics.Value.Sectors} sectors  ·  {Studio.Settings.Palette.Value}  ·  {(Studio.Playing?"Living":"Paused")}";
        if(r.Width>=760) StudioStyle.DrawText(canvas,renderer,new(r.Right-Math.Min(330,r.Width*.4f),r.Top,Math.Min(330,r.Width*.4f),36),
            info,StudioStyle.Muted,13);
        string? error=editors.Select(e=>e.ValidationError).FirstOrDefault(e=>e!=null);
        StudioStyle.DrawText(canvas,renderer,new(r.Left+8,r.Bottom-Math.Min(28,r.Height),r.Width-16,Math.Min(28,r.Height)),
            error??status,error==null?StudioStyle.Muted:StudioStyle.Gold,13);
    }
    private void DrawPreview(SKCanvas canvas)
    {
        var r=previewBounds;
        if(r.Width<=0||r.Height<=0)return;
        Studio.EnsureSource();
        float side=Math.Min(r.Width*.47f,r.Height-30);
        if(side<=0)return;
        var square=SKRect.Create(r.X+8,r.Y+24,side,side);
        StudioStyle.DrawText(canvas,renderer,new(r.X+6,r.Y,r.Width-12,24),"SOURCE TILE",StudioStyle.Gold,13);
        canvas.DrawBitmap(Studio.Source.Tile,square);
        var origin=Optics.Wrap(Studio.Motion.Origin);
        float x=square.Left+(float)origin.X*side,y=square.Top+(float)origin.Y*side;
        using var paint=new SKPaint{Color=SKColors.White,Style=SKPaintStyle.Stroke,StrokeWidth=1.5f,IsAntialias=true};
        canvas.DrawCircle(x,y,5,paint);canvas.DrawLine(x-8,y,x+8,y,paint);canvas.DrawLine(x,y-8,x,y+8,paint);
        float tx=square.Right+12,tw=r.Right-tx;
        StudioStyle.DrawText(canvas,renderer,new(tx,r.Y+27,tw,24),"Wrapped origin",StudioStyle.Muted,13);
        StudioStyle.DrawText(canvas,renderer,new(tx,r.Y+51,tw,24),$"{origin.X:F2}, {origin.Y:F2}",StudioStyle.Text,15);
        var colors=SourceRenderer.Colors(Studio.Settings.Palette.Value,Studio.Settings.Custom.Value);
        paint.Style=SKPaintStyle.Fill;
        float chip=Math.Max(0,Math.Min(17,(tw-4)/colors.Length));
        for(int i=0;i<colors.Length;i++){paint.Color=colors[i];canvas.DrawRect(SKRect.Create(tx+i*chip,r.Y+83,chip-1,16),paint);}
    }
    public void Dispose()
    {
        if(disposed)return;
        disposed=true;
        palette.Cancel();
        Host.Dispose(); tabs.Dispose(); tabSource.Clear();
        Studio.Settings.Optics.ValueChanged-=OpticalChanged;
        foreach(var e in editors)
        {
            e.Parameter.ValueChanged-=ParameterChanged; e.ValidationChanged-=Redraw;
        }
        // Page hosts must withdraw their children before editor disposal.
        for(int i=resources.Count-1;i>=0;i--)resources[i].Dispose();
        foreach(var e in editors)e.Dispose();
        palette.Dispose();Studio.Dispose();
    }
}
