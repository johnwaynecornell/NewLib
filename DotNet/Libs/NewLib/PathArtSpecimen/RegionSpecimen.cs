using System.Diagnostics;
using NewLib;
using NewLib_Skia;
using SkiaSharp;

namespace PathArtSpecimen;

internal static class RegionSpecimen
{
    public static void Render(string directory, SKTypeface typeface)
    {
        using var shape=new SKPath{FillType=SKPathFillType.EvenOdd};
        shape.AddCircle(65,68,27);shape.AddCircle(65,68,12);
        shape.AddRect(new SKRect(116,42,149,95));
        shape.AddCircle(216,125,21);
        var watch=Stopwatch.StartNew();
        var expanded=SkiaPathAdapter.Convert(shape).Expand(.8).Resolve();
        Console.WriteLine($"Region specimen: {expanded.pathIndex} primitives, expansion/resolution {watch.Elapsed.TotalMilliseconds:F2} ms");
        var geometric=expanded.Split(0);
        using var image=new SKBitmap(900,250);
        using var canvas=new SKCanvas(image);
        canvas.Clear(SKColor.Parse("#10141C"));
        using var paint=new SKPaint{IsAntialias=true};
        using var font=new SKFont(typeface,14);
        for(int i=0;i<3;i++)
        {
            double extent=new[]{0d,12d,35d}[i];
            watch.Restart();var groups=expanded.Split(extent);
            double ms=watch.Elapsed.TotalMilliseconds;
            Console.WriteLine($"Extent {extent}: {groups.Length} regions, {groups.Sum(g=>g.pathIndex)} primitives, {ms:F2} ms partition");
            // Compare raw nearest-field work at the same influence extent. This
            // measures distance generation only, not an independent fill/composite.
            var combined=Measure(new[]{expanded},extent);
            var normalized=Measure(groups,extent);
            Console.WriteLine($"  Combined {combined.Samples} samples / {combined.Ms:F2} ms; " +
                $"normalized {normalized.Samples} samples / {normalized.Ms:F2} ms");
            canvas.Save();canvas.Translate(i*300+10,22);
            paint.Style=SKPaintStyle.Fill;paint.Color=SKColor.Parse("#28495B");
            canvas.DrawPath(shape,paint);
            paint.Style=SKPaintStyle.Stroke;paint.StrokeWidth=1.4f;paint.Color=SKColor.Parse("#58F6DD");
            canvas.DrawPath(shape,paint);
            foreach(var g in geometric)
            {
                var b=Bounds(g,0);paint.Color=SKColor.Parse("#B48CFF");paint.StrokeWidth=1;
                canvas.DrawRect(b,paint);
                paint.Color=SKColor.Parse("#FFB86B");
                using var dash=SKPathEffect.CreateDash([3,3],0);
                paint.PathEffect=dash;canvas.DrawRect(Bounds(g,extent),paint);paint.PathEffect=null;
            }
            foreach(var g in groups)
            {
                paint.Color=SKColors.White;paint.StrokeWidth=1.5f;
                canvas.DrawRect(Bounds(g,extent),paint);
            }
            paint.Style=SKPaintStyle.Fill;paint.Color=SKColors.White;
            canvas.DrawText($"Extent {extent} / {groups.Length} region(s)",0,-5,SKTextAlign.Left,font,paint);
            canvas.Restore();
        }
        paint.Style=SKPaintStyle.Fill;
        foreach(var (label,color,x) in new[]{
            ("Geometry","#58F6DD",20),("Geometric bounds","#B48CFF",200),
            ("Individual influence","#FFB86B",420),("Final region","#FFFFFF",680)})
        {
            paint.Color=SKColor.Parse(color);
            canvas.DrawText(label,x,239,SKTextAlign.Left,font,paint);
        }
        using var result=SKImage.FromBitmap(image);
        using var encoded=result.Encode(SKEncodedImageFormat.Png,100);
        using var file=new FileStream(Path.Combine(directory,"regions.png"),FileMode.CreateNew);
        encoded.SaveTo(file);
    }

    private static (long Samples,double Ms) Measure(PathAdapter[] paths,double extent)
    {
        var timer=Stopwatch.StartNew();
        long samples=0;
        foreach(var path in paths)
        {
            path.OutputBoundingBox(out var lo,out var hi);
            int left=(int)Math.Floor(lo.x-extent),top=(int)Math.Floor(lo.y-extent);
            int width=(int)Math.Ceiling(hi.x+extent)+1-left,
                height=(int)Math.Ceiling(hi.y+extent)+1-top;
            samples+=path.ComputeDistances(width,height,left,top).LongLength;
        }
        return(samples,timer.Elapsed.TotalMilliseconds);
    }

    private static SKRect Bounds(PathAdapter p,double extent)
    {
        p.OutputBoundingBox(out var a,out var b);
        return new((float)(a.x-extent),(float)(a.y-extent),(float)(b.x+extent),(float)(b.y+extent));
    }
}
