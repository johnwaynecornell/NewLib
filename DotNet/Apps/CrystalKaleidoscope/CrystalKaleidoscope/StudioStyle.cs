using System.Drawing;
using CrystalLayout;
using CrystalSkia.net;
using SkiaSharp;

namespace CrystalKaleidoscope;

internal static class StudioStyle
{
    internal static readonly SKColor Ink = SKColor.Parse("#101525"), Panel = SKColor.Parse("#1A2236"),
        Text = SKColor.Parse("#E7EDF8"), Muted = SKColor.Parse("#A5B2CE"), Accent = SKColor.Parse("#70E6D1"),
        Violet = SKColor.Parse("#BCA3FF"), Gold = SKColor.Parse("#F3C77F"), Border = SKColor.Parse("#394761");
    internal static readonly CrystalButtonStyle Button = new() {
        Background=Panel, Border=Border, FocusBorder=Accent, HoverBackground=new(40,56,75),
        PressedBackground=Ink, CornerRadius=5, Padding=new SizeF(7,3),
        Font=new(){Foreground=Text,SuggestedFontSize=14}
    };
    internal static readonly CrystalSliderStyle Slider = new() {Track=Border,Accent=Accent,Extended=Muted,Focus=Violet};
    internal static Color ToColor(SKColor c)=>Color.FromArgb(c.Alpha,c.Red,c.Green,c.Blue);

    internal static LayoutParticipant Fill(string label,Action<RectangleF> place) =>
        new((o,s,_)=>[new(o,s,label)],(p,at)=>place(new(at.X,at.Y,p.Size.Width,p.Size.Height)));
    internal static void Arrange(LayoutProposition plan,(float X,float Y) at)
    {
        foreach(var s in plan.Children) s.Proposition.Participant.Arrange(s.Proposition,(at.X+s.Offset.X,at.Y+s.Offset.Y));
    }
    internal static void Add(List<LayoutSlot> slots, ILayoutParticipant p,float x,float y,float w,float h)
    {
        if(w>0 && h>0 && p.Suggest((w,h)).FirstOrDefault() is {} plan) slots.Add(new(plan,(x,y)));
    }
    internal static void DrawText(SKCanvas canvas, AnsiSkiaRenderer renderer, RectangleF bounds, string value, SKColor color, float size=14)
    {
        if(bounds.Width<=0||bounds.Height<=0)return;
        using var restore=new SKAutoCanvasRestore(canvas,true);
        canvas.ClipRect(new SKRect(bounds.Left,bounds.Top,bounds.Right,bounds.Bottom));
        using var font=new SKFont(renderer.GetTypeface(renderer.FontFamily),Math.Min(size,bounds.Height*.8f));
        using var paint=new SKPaint{Color=color,IsAntialias=true};
        canvas.DrawText(value,bounds.Left+3,bounds.Top+(bounds.Height+font.Size)*.5f-2,font,paint);
    }
}
