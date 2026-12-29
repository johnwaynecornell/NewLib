using NewLib;
using SkiaSharp;

namespace NewLib_Crystal;

/// <summary>Borrowed palette visualization shared by editors and graphical preset browsers.
/// The resolved distribution and explicit anchors share one numerical axis.</summary>
public static class PaletteStrip
{
    internal readonly record struct Range(double Minimum,double Maximum)
    {
        internal static Range Of(PaletteDefinition value)=>new(Math.Min(value.DomainMinimum,value.Resolved.Minimum),
            Math.Max(value.DomainMaximum,value.Resolved.Maximum));
        internal double Fraction(double value)
        {
            double span=Maximum-Minimum;
            return Math.Clamp(double.IsFinite(span)?(value-Minimum)/span:
                (value/2-Minimum/2)/(Maximum/2-Minimum/2),0,1);
        }
        internal double At(double fraction)
        {
            fraction=Math.Clamp(fraction,0,1);
            if(fraction==0)return Minimum;
            if(fraction==1)return Maximum;
            return Minimum*(1-fraction)+Maximum*fraction;
        }
        internal bool Contains(double value)=>value>=Minimum&&value<=Maximum;
    }
    internal static float Inset(float width)=>Math.Min(5,width/4);
    internal static float X(Range range,float width,double value)=>Inset(width)+(width-2*Inset(width))*(float)range.Fraction(value);

    public static void Draw(SKCanvas canvas,SKRect bounds,PaletteDefinition value,SKColor accent,int selected=-1)
        =>Draw(canvas,bounds,value,accent,selected,Range.Of(value));

    internal static void Draw(SKCanvas canvas,SKRect bounds,PaletteDefinition value,SKColor accent,int selected,Range range)
    {
        if(bounds.Width<=0||bounds.Height<=0)return;
        using var restore=new SKAutoCanvasRestore(canvas,true);
        canvas.ClipRect(bounds);
        ColorParameterEditor.DrawSwatch(canvas,bounds,default);
        using var paint=new SKPaint{IsAntialias=true};
        int n=Math.Clamp((int)bounds.Width,1,1024);
        for(int i=0;i<n;i++)
        {
            double fraction=((i+.5)*bounds.Width/n-Inset(bounds.Width))/(bounds.Width-2*Inset(bounds.Width));
            var c=value.Resolved.Evaluate(range.At(fraction));
            paint.Color=ColorParameterEditor.DisplayColor(new((float)Math.Clamp(c.r,0,1),(float)Math.Clamp(c.g,0,1),
                (float)Math.Clamp(c.b,0,1),(float)Math.Clamp(c.a,0,1)));
            canvas.DrawRect(SKRect.Create(bounds.Left+i*bounds.Width/n,bounds.Top,bounds.Width/n+.1f,bounds.Height),paint);
        }
        // Identity ticks live on opposite edges; authored stops share the centerline.
        using var font=new SKFont(SKTypeface.Default,Math.Min(9,bounds.Height*.32f));
        Reference(0,true);Reference(1,false);
        float radius=Math.Min(3.5f,bounds.Height*.19f);
        for(int i=0;i<value.Stops.Count;i++)
        {
            float x=bounds.Left+X(range,bounds.Width,value.Resolved.Stops[i].Position);
            float r=i==selected?Math.Min(radius+1,bounds.Height*.24f):radius;
            bool anchored=value.Stops[i].Position.HasValue;
            paint.Color=SKColors.Black;paint.Style=SKPaintStyle.Stroke;paint.StrokeWidth=3;
            canvas.DrawCircle(x,bounds.MidY,r,paint);
            paint.Color=i==selected?accent:SKColors.White;paint.StrokeWidth=1.5f;
            paint.Style=anchored?SKPaintStyle.Fill:SKPaintStyle.Stroke;
            canvas.DrawCircle(x,bounds.MidY,r,paint);
        }
        void Reference(double v,bool top)
        {
            if(!range.Contains(v))return;
            float x=bounds.Left+X(range,bounds.Width,v);
            float y=top?bounds.Top:bounds.Bottom;
            float direction=top?1:-1;
            paint.Style=SKPaintStyle.Stroke;paint.StrokeWidth=3;paint.Color=SKColors.Black;
            canvas.DrawLine(x,y,x,y+direction*bounds.Height*.22f,paint);
            paint.StrokeWidth=1;paint.Color=SKColors.White;
            canvas.DrawLine(x,y,x,y+direction*bounds.Height*.22f,paint);
            float labelX=Math.Clamp(x+2,bounds.Left,Math.Max(bounds.Left,bounds.Right-font.Size));
            float baseline=top?bounds.Top+font.Size:bounds.Bottom-1;
            paint.Style=SKPaintStyle.Stroke;paint.StrokeWidth=2;paint.Color=SKColors.Black;
            canvas.DrawText(top?"0":"1",labelX,baseline,font,paint);
            paint.Style=SKPaintStyle.Fill;paint.Color=SKColors.White;
            canvas.DrawText(top?"0":"1",labelX,baseline,font,paint);
        }
    }
}
