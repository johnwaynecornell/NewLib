using System.Diagnostics;
using CrystalImageLab.Operations;
using Lightning;
using NewLib;
using NewLib_Skia;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Compare the reference and prepared classifications in the production field pipeline.</summary>
internal static class FillClassificationSpecimen
{
    private const string Poem = """
        From thought to form,
        From form to light,
        We shape the unseen,
        And bring it to sight.
        Through curious minds,
        And hands that create,
        New worlds emerge,
        Where ideas germinate.
        Let wonder guide us,
        Let knowledge flow,
        The freedom to create,
        The freedom to grow.
        """;
    internal static int Run(string directory,int workers)
    {
        Directory.CreateDirectory(directory);
        _Threading.Batch? batch=null;
        try
        {
            if(workers>1)_Threading.Batch.batch=batch=new(workers);
            using var op=new TypesetOperation();
            var s=op.Settings with {Palette=TypesetOperation.Preset(1)};
            var text=s.Typography with {Text=Poem,Size=120,Fit=true};
            var cases=new (string Name,int Side,TypesetSettings Settings)[]
            {
                ("12-lines",1024,s with {Typography=text}),
                ("few-glyphs",1024,s with {Typography=text with {Text="A O B g Q"}}),
                ("ornament",640,s with {Svg=new(SvgSpecimens.All[10].Markup,.85,PathInterpretation.Silhouette,0,TextAnchor.Center)}),
                ("disconnected",640,s with {Svg=new(SvgSpecimens.All[9].Markup,.85,PathInterpretation.Silhouette,0,TextAnchor.Center)}),
                ("mixed-fill",640,s with {Svg=new("""
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100">
                    <path fill-rule="evenodd" d="M5 5H90V90H5Z M25 25H70V70H25Z"/>
                    <circle cx="70" cy="40" r="20"/>
                    <path fill="none" d="M10 40 Q50 100 90 40"/>
                    <path d="M12 95 L34 50 L52 95"/>
                    </svg>
                    """,.85,PathInterpretation.Silhouette,0,TextAnchor.Center)})
            };
            Console.WriteLine($"Workers: {Math.Max(1,workers)}");
            using(var warm=new TypographyFieldCache())warm.Render(new FEisel(64,64),s,false);
            foreach(var (name,side,settings) in cases)
            {
                var source=new FEisel(side,side);
                source.Fill((_,_)=>new rgba_f(.014f,.02f,.045f,1));
                FEisel? reference=null;
                foreach(bool prepared in new[]{false,true})
                {
                    using var cache=new TypographyFieldCache(usePreparedFill:prepared);
                    var stopwatch=Stopwatch.StartNew();
                    var output=cache.Render(source,settings,false);
                    double total=stopwatch.Elapsed.TotalMilliseconds;
                    var times=cache.Milliseconds;
                    var stats=cache.FillStatistics;
                    Console.WriteLine($"{name} {(prepared?"prepared":"reference")}: original={cache.OriginalPrimitiveCount} expanded={cache.PrimitiveCount} regions={cache.RegionCount} samples={cache.FieldSamples} fieldBytes={cache.FieldSamples*8} acquire={times.Geometry:F2} expand={times.Expansion:F2} partition={cache.PartitionMilliseconds:F2} nearest={cache.NearestMilliseconds:F2} prep={cache.FillPreparationMilliseconds:F2} fill={cache.FillMilliseconds:F2} field={times.Field:F2} treatment={times.Treatment:F2} total={total:F2} nativeQueries={(prepared?stats.ReferenceQueries.ToString():"not counted")} referenceSamples={(prepared?0:cache.FieldSamples)} ambiguous={stats.BoundarySamples} preparedBytes={cache.PreparedFillBytes} scratchBytes={stats.ScratchBytes}");
                    if(!prepared)reference=output;
                    else
                    {
                        for(int y=0;y<side;y++)for(int x=0;x<side;x++)
                            if(!output.m[y,x].Equals(reference!.m[y,x]))
                                throw new InvalidOperationException($"{name}: rendered mismatch at {x},{y}.");
                        var stages=cache.MeasureSeparateStages(source,settings);
                        Console.WriteLine($"  exact FEisel equality; isolated palette={stages.Palette:F2} composition={stages.Composition:F2} ms");
                        WorkingImage.SavePng(output,Path.Combine(directory,name+".png"));
                    }
                }
            }
            CompareMask(directory);
            return 0;
        }
        finally
        {
            _Threading.Batch.batch=null;
            if(batch is not null){batch.Exit();batch.Complete?.Dispose();batch.Initiate.Dispose();}
        }
    }

    // Test the tempting un-antialiased Skia mask candidate at the exact integer
    // sample centers. A rasterizer's edge inclusion is not Contains' contract.
    private static void CompareMask(string directory)
    {
        const int left=-20,top=-20,w=200,h=160;
        using var path=new SKPath{FillType=SKPathFillType.EvenOdd};
        path.MoveTo(0,0);path.LineTo(150,0);path.LineTo(70,123);path.Close();
        path.AddOval(new SKRect(35,15,105,80));
        path.MoveTo(100,90);path.CubicTo(180,20,180,150,100,90);
        var timer=Stopwatch.StartNew();
        var reference=new byte[w*h];
        for(int j=0;j<h;j++)for(int i=0;i<w;i++)reference[j*w+i]=(byte)(path.Contains(left+i,top+j)?1:0);
        double refMs=timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        using var mask=new SKBitmap(w,h);using var canvas=new SKCanvas(mask);
        canvas.Clear(SKColors.Black);
        canvas.Translate(.5f-left,.5f-top);
        using var paint=new SKPaint{IsAntialias=false,Color=SKColors.White,Style=SKPaintStyle.Fill};
        canvas.DrawPath(path,paint);canvas.Flush();
        double maskMs=timer.Elapsed.TotalMilliseconds;
        timer.Restart();
        var fill=new PreparedFill(path);var bytes=new byte[w*h];
        double prepMs=timer.Elapsed.TotalMilliseconds;timer.Restart();
        fill.ClassifyRows(left,top,w,h,(j,row)=>row.CopyTo(bytes.AsSpan(j*w,w)));
        double classifyMs=timer.Elapsed.TotalMilliseconds;
        int preparedDiff=0,maskDiff=0;
        using var sheet=new SKBitmap(w*4,h);
        for(int j=0;j<h;j++)for(int i=0;i<w;i++)
        {
            int n=j*w+i;
            bool r=reference[n]!=0,p=bytes[n]!=0,m=mask.GetPixel(i,j).Red!=0;
            if(r!=p)preparedDiff++;
            if(r!=m)maskDiff++;
            sheet.SetPixel(i,j,r?SKColors.White:SKColors.Black);
            sheet.SetPixel(w+i,j,p?SKColors.White:SKColors.Black);
            sheet.SetPixel(2*w+i,j,m?SKColors.White:SKColors.Black);
            sheet.SetPixel(3*w+i,j,r!=p?SKColors.Red:r!=m?SKColors.Yellow:SKColors.Black);
        }
        using var data=sheet.Encode(SKEncodedImageFormat.Png,100);
        using var stream=new FileStream(Path.Combine(directory,"classification.png"),FileMode.CreateNew);data.SaveTo(stream);
        Console.WriteLine($"Mask candidate: {w*h} samples, Contains {refMs:F2} ms, mask {maskMs:F2} ms (excludes readback), {maskDiff} differences; prepared {prepMs:F2}+{classifyMs:F2} ms, {preparedDiff} differences");
        if(preparedDiff!=0)throw new InvalidOperationException("Prepared classification differed from reference.");
    }
}
