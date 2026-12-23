using CrystalCatalystLibrary.net;
using System.Drawing;
using System.Globalization;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using NewLib;
using SkiaSharp;

namespace NewLib_Crystal;

/// <summary>Edits complete immutable definitions. The selected index and textual drafts
/// are presentation state; all colors and positions come from the parameter.</summary>
public sealed class CrystalPaletteEditor : CrystalParameterEditor
{
    private readonly Parameter<PaletteDefinition> parameter;
    private readonly CrystalParameterEditorOptions options;
    private readonly List<(CrystalText Label, CrystalButton Button)> buttons = [];
    private readonly CrystalTextEditor[] fields = new CrystalTextEditor[7];
    private readonly List<(ILayoutParticipant Part, int Row, float X, float Width)> parts;
    private readonly CrystalText selection, lower, upper;
    private RectangleF strip;
    private int selected, editing = -1;
    public int SelectedIndex => selected;
    public PaletteDefinition Value => parameter.Value;

    public CrystalPaletteEditor(Parameter<PaletteDefinition> parameter, CrystalParameterEditorOptions options,
        Action<Action<rgba_f>>? showNamedColors = null)
        : this(parameter, options, showNamedColors, []) { }

    private CrystalPaletteEditor(Parameter<PaletteDefinition> parameter, CrystalParameterEditorOptions options,
        Action<Action<rgba_f>>? showNamedColors, List<(ILayoutParticipant Part, int Row, float X, float Width)> parts)
        : base(parameter, new CrystalLayoutHost(new LayoutParticipant(
            (o,s,orientation) => [new(o,s,"Palette editor",orientation, Slots(parts,s))],
            (p,at) => { foreach(var slot in p.Children) slot.Proposition.Participant.Arrange(slot.Proposition,
                (at.X+slot.Offset.X,at.Y+slot.Offset.Y)); })))
    {
        this.parameter = parameter; this.options = options; this.parts = parts;
        var stripLayout = Fill("Palette strip", r => strip = r);
        parts.Add((stripLayout,0,0,1)); Host.Bind(stripLayout,DrawStrip,new MarkerPicker(this));
        selection = Button("Stop",1,0,.34f,()=>Select((selected+1)%Value.Stops.Count));
        Button("‹",1,.34f,.10f,()=>Select(Math.Max(0,selected-1)));
        Button("+",1,.44f,.14f,Insert);
        Button("−",1,.58f,.14f,Remove);
        Button("←",1,.72f,.14f,()=>Move(-1));
        Button("→",1,.86f,.14f,()=>Move(1));
        Button("Anchor / auto",2,0,.40f,ToggleAnchor);
        Field(0,2,.40f,.60f);
        Label("Domain min",3,0,.23f); Field(1,3,.23f,.27f);
        Label("max",3,.50f,.16f); Field(2,3,.66f,.34f);
        lower = Button("Lower",4,0,.5f,()=>Change(v=>v.WithBoundaries(Toggle(v.Lower),v.Upper)));
        upper = Button("Upper",4,.5f,.5f,()=>Change(v=>v.WithBoundaries(v.Lower,Toggle(v.Upper))));
        for(int i=0;i<4;i++)
        {
            int row=5+i/2; float x=(i%2)*.5f;
            Label("RGBA"[i].ToString(),row,x,.09f); Field(i+3,row,x+.09f,.41f);
        }
        Button("Named colors ▸",7,0,1,()=>showNamedColors?.Invoke(c=>ChangeColor(new(c.r,c.g,c.b,c.a))),
            showNamedColors is not null);
        Initialize();
    }

    private static IEnumerable<LayoutSlot> Slots(List<(ILayoutParticipant Part,int Row,float X,float Width)> parts,
        (float Width,float Height) size)
    {
        float row=size.Height/8;
        foreach(var p in parts)
            if(p.Part.Suggest((Math.Max(0,p.Width*size.Width-2),row)).FirstOrDefault() is {} plan)
                yield return new(plan,(p.X*size.Width,p.Row*row));
    }
    private static LayoutParticipant Fill(string name,Action<RectangleF> place) =>
        new((o,s,_)=>[new(o,s,name)],(p,at)=>place(new(at.X,at.Y,p.Size.Width,p.Size.Height)));

    private CrystalText Button(string text,int row,float x,float width,Action action,bool available=true)
    {
        var label=new CrystalText(text,options.Renderer);
        var button=new CrystalButton(label){Style=options.ButtonStyle,Enabled=available&&!parameter.IsReadOnly};
        button.Activated+=_=>action(); buttons.Add((label,button)); Host.Bind(button);
        parts.Add((button.Layout,row,x,width)); return label;
    }
    private void Label(string text,int row,float x,float width)
    {
        // Labels are disabled buttons solely for their existing text layout.
        Button(text,row,x,width,()=>{},false);
    }
    private void Field(int index,int row,float x,float width)
    {
        var field=fields[index]=options.CreateTextEditor(); field.MultiLine=false;
        field.IsReadOnly=parameter.IsReadOnly;
        field.Changed+=()=>Edit(index);
        var part=Fill("Palette value",r=>field.Bounds=r);
        parts.Add((part,row,x,width)); Host.Bind(part,field.OnDraw,field,field);
    }
    private void Edit(int i)
    {
        if(Synchronizing||!Enabled||parameter.IsReadOnly) return;
        editing=i;
        try
        {
            string text=fields[i].Text.Trim();
            if(i==0&&text.Length==0) { Change(v=>Replace(v,v.Stops[selected] with {Position=null}),true); return; }
            if(!double.TryParse(text,NumberStyles.Float,CultureInfo.InvariantCulture,out double n)||!double.IsFinite(n))
            { SetError("Enter a finite number (blank position distributes)."); return; }
            Change(v=>i switch
            {
                0=>Replace(v,v.Stops[selected] with {Position=n}),
                1=>v.WithDomain(n,v.DomainMaximum),
                2=>v.WithDomain(v.DomainMinimum,n),
                _=>Replace(v,v.Stops[selected] with {Color=Channel(v.Stops[selected].Color,i-3,n)})
            },true);
        }
        finally { editing=-1; }
    }
    public void EditText(int field,string text)=>fields[field].Text=text;
    private static rgba_d Channel(rgba_d c,int i,double n)=>i switch
    {0=>new(n,c.g,c.b,c.a),1=>new(c.r,n,c.b,c.a),2=>new(c.r,c.g,n,c.a),_=>new(c.r,c.g,c.b,n)};
    private PaletteDefinition Replace(PaletteDefinition v,PaletteStop stop)
    {var a=v.Stops.ToArray();a[selected]=stop;return v.WithStops(a);}
    private bool Change(Func<PaletteDefinition,PaletteDefinition> proposal,bool draft=false)
    {
        if(!Enabled||parameter.IsReadOnly) return false;
        try{return TryCommit(proposal(Value),draft);}
        catch(ArgumentException e){SetError(e.Message);return false;}
    }
    public void Select(int index)
    {selected=Math.Clamp(index,0,Value.Stops.Count-1);Synchronize();}
    public void Insert()
    {
        int index=selected+1;
        // Insert before the final stop when possible, preserving explicit endpoints.
        if(index==Value.Stops.Count&&index>1) index--;
        else if(Value.Stops.Count==1&&Value.Stops[0].Position>=Value.DomainMaximum)index=0;
        if(Change(v=>{var a=v.Stops.ToList();a.Insert(index,new(null,v.Stops[selected].Color));return v.WithStops(a);}))
            Select(index);
    }
    public void Remove()
    {
        if(Value.Stops.Count<=1)return;
        int index=selected;
        if(Change(v=>{var a=v.Stops.ToList();a.RemoveAt(index);return v.WithStops(a);}))Select(index);
    }
    public void Move(int delta)
    {
        int from=selected,to=from+delta;
        if(to<0||to>=Value.Stops.Count)return;
        if(Change(v=>{var a=v.Stops.ToList();(a[from],a[to])=(a[to],a[from]);return v.WithStops(a);}))Select(to);
    }
    public void ToggleAnchor()=>Change(v=>Replace(v,v.Stops[selected] with
        {Position=v.Stops[selected].Position.HasValue?null:v.Resolved.Stops[selected].Position}));
    public void ChangeColor(rgba_d color)=>Change(v=>Replace(v,v.Stops[selected] with {Color=color}));
    private static PaletteBoundary Toggle(PaletteBoundary mode)=>mode==PaletteBoundary.Hold?PaletteBoundary.Transparent:PaletteBoundary.Hold;

    protected override void Present(object? actual,bool preserveDraft)
    {
        if(actual is not PaletteDefinition v)return;
        selected=Math.Clamp(selected,0,v.Stops.Count-1);
        var s=v.Stops[selected]; var c=s.Color;
        double?[] values=[s.Position,v.DomainMinimum,v.DomainMaximum,c.r,c.g,c.b,c.a];
        for(int i=0;i<values.Length;i++)
            if(!preserveDraft||i!=editing)fields[i].Text=values[i]?.ToString("G",CultureInfo.InvariantCulture)??"";
        selection.Text=$"{(s.Position.HasValue?"●":"○")} {selected+1}/{v.Stops.Count}  {v.Resolved.Stops[selected].Position:G5}";
        lower.Text="Lower: "+v.Lower; upper.Text="Upper: "+v.Upper;
        Host.InvalidateLayout();
    }
    private void DrawStrip(SKCanvas canvas)
    {
        if(strip.Width<=0||strip.Height<=0)return;
        var v=Value.Resolved; using var paint=new SKPaint{IsAntialias=true};
        float top=strip.Top, h=strip.Height*.68f;
        ColorParameterEditor.DrawSwatch(canvas,new(strip.Left,top,strip.Right,top+h),default);
        int n=Math.Clamp((int)strip.Width,1,1024);
        for(int i=0;i<n;i++)
        {
            var c=v.Evaluate(v.Minimum*(1-(i+.5)/n)+v.Maximum*((i+.5)/n));
            paint.Color=ColorParameterEditor.DisplayColor(new((float)Math.Clamp(c.r,0,1),(float)Math.Clamp(c.g,0,1),
                (float)Math.Clamp(c.b,0,1),(float)Math.Clamp(c.a,0,1)));
            canvas.DrawRect(SKRect.Create(strip.Left+i*strip.Width/n,top,strip.Width/n+.1f,h),paint);
        }
        for(int i=0;i<v.Stops.Count;i++)
        {
            float x=strip.Left+Math.Clamp(v.Maximum==v.Minimum?.5f:(float)((v.Stops[i].Position/2-v.Minimum/2)/(v.Maximum/2-v.Minimum/2)),0,1)*strip.Width;
            paint.Color=i==selected?SKColors.Cyan:SKColors.LightGray;
            paint.Style=Value.Stops[i].Position.HasValue?SKPaintStyle.Fill:SKPaintStyle.Stroke;
            canvas.DrawCircle(Math.Clamp(x,strip.Left+3,Math.Max(strip.Left+3,strip.Right-3)),top+h+4,3,paint);
        }
    }
    private sealed class MarkerPicker(CrystalPaletteEditor owner) : ICrystalInteractionTarget
    {
        public RectangleF Bounds {get=>owner.strip;set=>owner.strip=value;}
        public void PointerDown(PointF position,CrystalMouseButton button)
        {
            if(button!=CrystalMouseButton.Left||Bounds.Width<=0)return;
            var p=owner.Value.Resolved;
            double fraction=Math.Clamp(position.X/Bounds.Width,0,1);
            double at=p.Minimum*(1-fraction)+p.Maximum*fraction;
            int nearest=Enumerable.Range(0,p.Stops.Count).MinBy(i=>Math.Abs(p.Stops[i].Position-at));
            owner.Select(nearest);
        }
        public void PointerMove(PointF position){}
        public void PointerUp(PointF position,CrystalMouseButton button){}
        public void SetFocus(bool focused){}
        public void OnIdle(double timeSeconds){}
        public void KeyDown(KeyCode key,bool shift,bool control){}
        public void TextInput(string text){}
    }
    protected override void DisposePresentation()
    {
        foreach(var f in fields)f.Dispose();
        foreach(var (label,button) in buttons){button.Dispose();label.Dispose();}
    }
}
