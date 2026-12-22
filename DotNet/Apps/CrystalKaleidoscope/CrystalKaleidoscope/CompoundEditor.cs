using System.Drawing;
using CrystalLayout;
using CrystalSkia.net;
using JWCEssentials.net.Binding;
using SkiaSharp;

namespace CrystalKaleidoscope;

/// <summary>Studio-local member presentations over a single immutable parameter.
/// The delegates read the latest record and propose a complete replacement.</summary>
internal sealed class CompoundEditor<T> : CrystalParameterEditor where T : class
{
    private readonly Parameter<T> value;
    private readonly AnsiSkiaRenderer renderer;
    private readonly List<Row> rows;
    private readonly List<IDisposable> owned = [];
    private sealed record Row(ILayoutParticipant Label, ILayoutParticipant Control, Action Refresh);
    internal int RowCount => rows.Count;

    internal CompoundEditor(Parameter<T> parameter, AnsiSkiaRenderer renderer, Action<CompoundEditor<T>> build)
        : this(parameter,renderer,build,[]) {}
    private CompoundEditor(Parameter<T> parameter, AnsiSkiaRenderer renderer, Action<CompoundEditor<T>> build,List<Row> rows)
        : base(parameter,new CrystalLayoutHost(new LayoutParticipant((o,s,orientation)=>
        {
            var slots=new List<LayoutSlot>();
            float row=Math.Min(34,s.Height/Math.Max(1,rows.Count));
            for(int i=0;i<rows.Count;i++)
            {
                StudioStyle.Add(slots,rows[i].Label,0,i*row,s.Width*.48f,row);
                StudioStyle.Add(slots,rows[i].Control,s.Width*.48f,i*row,s.Width*.52f,row);
            }
            return [new(o,s,"Composite settings",orientation,slots)];
        },StudioStyle.Arrange)))
    {
        value=parameter; this.renderer=renderer; this.rows=rows;
        build(this);
        Initialize();
    }

    internal void Slider(string name,float min,float max,Func<T,float> get,Func<T,float,T> propose,string format="0.00")
    {
        var slider=new CrystalSlider(()=>get(value.Value),v=>TryCommit(propose(value.Value,v)),min,max)
            {Style=StudioStyle.Slider};
        owned.Add(slider);
        var label=Label(()=> $"{name}  {get(value.Value).ToString(format,System.Globalization.CultureInfo.InvariantCulture)}");
        Host.Bind(slider.Layout,slider.OnDraw,value.IsReadOnly?null:slider,slider);
        rows.Add(new(label,slider.Layout,slider.Refresh));
    }
    internal void Choice<TChoice>(string name,Func<T,TChoice> get,Func<T,TChoice,T> propose,TChoice[] choices)
    {
        var text=new CrystalText("",renderer);
        var button=new CrystalButton(text){Style=StudioStyle.Button,Enabled=!value.IsReadOnly};
        owned.Add(text);owned.Add(button);
        button.Activated+=_=>
        {
            int i=Array.IndexOf(choices,get(value.Value));
            TryCommit(propose(value.Value,choices[(i+1)%choices.Length]));
        };
        Host.Bind(button);
        rows.Add(new(Label(()=>name),button.Layout,()=>text.Text=get(value.Value)?.ToString()??""));
    }
    private ILayoutParticipant Label(Func<string> text)
    {
        RectangleF area=default;
        var layout=StudioStyle.Fill("Member",r=>area=r);
        Host.Bind(layout,c=>StudioStyle.DrawText(c,renderer,area,text(),StudioStyle.Text));
        return layout;
    }
    protected override void Present(object? actual,bool preserveDraft)
    {
        foreach(var row in rows) row.Refresh();
    }
    protected override void DisposePresentation()
    {
        for(int i=owned.Count-1;i>=0;i--)owned[i].Dispose();
    }
}
