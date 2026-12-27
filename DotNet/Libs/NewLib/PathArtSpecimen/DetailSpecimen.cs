using NewLib;
using NewLib_Skia;
using SkiaSharp;
using System.Diagnostics;

namespace PathArtSpecimen;

/// <summary>Original curves, directed segments and identical palette treatments.
/// The precise original SKPath supplies fill, not the approximating polyline.</summary>
internal static class DetailSpecimen
{
    public static void Render(string directory,SKTypeface typeface,SKPath original)
    {
        const int w=320,h=250;
        var raw=SkiaPathAdapter.Convert(original);
        var modes=new[]{("Historical · 0.8 px",raw.Expand(.8)),
            ("Adaptive · 0.8 px",raw.Expand(.8,null)),("Adaptive · 4 px",raw.Expand(4,null))};
        using var image=new SKBitmap(3*w,2*h+65);
        using var canvas=new SKCanvas(image);canvas.Clear(SKColor.Parse("#10141C"));
        using var paint=new SKPaint{IsAntialias=true};
        using var font=new SKFont(typeface,15);
        var palette=ArtField.JewelPalette();
        double[,]? reference=null;
        for(int i=0;i<modes.Length;i++)
        {
            var (label,geometry)=modes[i];
            canvas.Save();canvas.Translate(i*w,40);
            paint.Style=SKPaintStyle.Stroke;paint.StrokeWidth=1.4f;paint.Color=SKColor.Parse("#58F6DD");
            canvas.DrawPath(original,paint);
            paint.StrokeWidth=.8f;paint.Color=SKColor.Parse("#FFB86B");
            geometry.Outline((_,a,b)=>canvas.DrawLine((float)a.x,(float)a.y,(float)b.x,(float)b.y,paint));
            paint.Style=SKPaintStyle.Fill;paint.Color=SKColor.Parse("#B48CFF");
            for(int j=0;j<geometry.pathIndex;j++)
            {
                var a=geometry.path[j].A;canvas.DrawCircle((float)a.x,(float)a.y,i==0?.8f:2,paint);
            }
            paint.Color=SKColors.White;
            canvas.DrawText($"{label} · {geometry.pathIndex} segments",10,-17,SKTextAlign.Left,font,paint);
            var watch=Stopwatch.StartNew();
            var field=geometry.ComputeDistances(w,h);
            double elapsed=watch.Elapsed.TotalMilliseconds;
            using var artistic=new SKBitmap(w,h);
            double max=0,sum=0;
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            {
                double d=Math.Abs(field[y,x]);
                if(reference is not null)
                {
                    double error=Math.Abs(d-Math.Abs(reference[y,x]));max=Math.Max(max,error);sum+=error;
                }
                var c=palette[(original.Contains(x,y)?-1:1)*Math.Min(d/18,1)];
                artistic.SetPixel(x,y,new SKColor(ToByte(c.r*c.a+.035*(1-c.a)),
                    ToByte(c.g*c.a+.025*(1-c.a)),ToByte(c.b*c.a+.08*(1-c.a))));
            }
            if(reference is null)reference=field;
            canvas.DrawBitmap(artistic,0,h+5);
            canvas.Restore();
            Console.WriteLine($"{label}: {geometry.pathIndex} segments, {elapsed:F2} ms scan, " +
                $"max unsigned difference {max:F5}, mean {sum/(w*h):F5} px versus historical");
        }
        paint.Color=SKColors.White;paint.Style=SKPaintStyle.Fill;
        canvas.DrawText("Cyan: original · Amber: finite chords · Violet: segment starts · Bottom: same palette and exact winding",
            12,2*h+57,SKTextAlign.Left,font,paint);
        using var encoded=image.Encode(SKEncodedImageFormat.Png,100);
        using var stream=new FileStream(Path.Combine(directory,"detail.png"),FileMode.CreateNew);encoded.SaveTo(stream);
        static byte ToByte(double v)=>(byte)Math.Round(Math.Clamp(v,0,1)*255);
    }
}
