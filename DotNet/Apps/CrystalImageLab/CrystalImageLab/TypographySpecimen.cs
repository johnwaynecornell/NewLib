using CrystalImageLab.Operations;
using CrystalSkia.net;
using Lightning;
using NewLib;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Window-free reproducible artistic specimen and phase timings.</summary>
internal static class TypographySpecimen
{
    internal static int CompareRegions(int workers)
    {
        _Threading.Batch? batch=null;
        try
        {
            if(workers>0)_Threading.Batch.batch=batch=new(workers);
            using var op=new TypesetOperation();
            var source=new FEisel(400,320);source.Fill(new rgba_f(.1f,.2f,.3f,.4f));
            var baseSettings=op.Settings with{Typography=op.Settings.Typography with
                {Text="O\n\nO",Size=54,Fit=false,LineSpacing=1.1}};
            // Warm the font/Skia and managed execution paths before timing.
            using(var warm=new TypographyFieldCache())warm.Render(source,baseSettings,true);
            var held=TypesetOperation.Preset(2).WithStops([
                new(-5,new(.2,.4,.6,.3)),new(0,new(.9,.8,.7,.8)),new(10,new(1,.5,.2,1))])
                .WithBoundaries(PaletteBoundary.Hold,PaletteBoundary.Hold);
            var cases=new[]{
                ("Separated / small",baseSettings with{Palette=TypesetOperation.Preset(2)}),
                ("Separated / large",baseSettings with{Palette=new PaletteDefinition([
                    new(-100,new(.1,.4,.8,0)),new(0,new(.9,.9,1,.8)),new(10,new(1,.5,.2,1))],
                    -100,10,PaletteBoundary.Transparent)}),
                ("Dense / nested",baseSettings with{Typography=baseSettings.Typography with
                    {Text="BOBOBO",LetterSpacing=-3},Palette=TypesetOperation.Preset(0)}),
                ("Unbounded",baseSettings with{Palette=held})
            };
            Console.WriteLine($"Typography region comparison ({workers} workers, 400x320):");
            Console.WriteLine("Case | Mode | Regions | Primitives | Samples | Acquire ms | Expand ms | Plan ms | Field ms | Paint ms | Total ms");
            foreach(var (name,settings) in cases)
            {
                FEisel? baseline=null;
                foreach(bool split in new[]{false,true})
                {
                    using var cache=new TypographyFieldCache(split,legacyExpansion:true);
                    var timer=System.Diagnostics.Stopwatch.StartNew();
                    var result=cache.Render(source,settings,false);
                    var total=timer.Elapsed.TotalMilliseconds;
                    var m=cache.Milliseconds;
                    Console.WriteLine($"{name} | {(split?"normalized":"combined")} | {cache.RegionCount} | {cache.PrimitiveCount} | {cache.FieldSamples} | {m.Geometry:F2} | {m.Expansion:F2} | {cache.PartitionMilliseconds:F2} | {m.Field:F2} | {m.Treatment:F2} | {total:F2}");
                    if(baseline is null)baseline=result;
                    else
                    {
                        double max=0;
                        for(int y=0;y<source.Height;y++)for(int x=0;x<source.Width;x++)
                        {
                            var a=baseline.m[y,x];var b=result.m[y,x];
                            max=Math.Max(max,Math.Max(Math.Abs(a.a-b.a),Math.Max(Math.Abs(a.r-b.r),
                                Math.Max(Math.Abs(a.g-b.g),Math.Abs(a.b-b.b)))));
                        }
                        Console.WriteLine($"Maximum channel difference: {max:G6}");
                    }
                }
            }
            return 0;
        }
        finally
        {
            _Threading.Batch.batch=null;
            if(batch is not null){batch.Exit();batch.Complete?.Dispose();batch.Initiate.Dispose();}
        }
    }

    internal static int CompareDetail(int workers,bool compact)
    {
        _Threading.Batch? batch=null;
        try
        {
            if(workers>1)_Threading.Batch.batch=batch=new(workers);
            using var op=new TypesetOperation();
            var source=new FEisel(compact?400:1024,compact?320:1024);source.Fill(new rgba_f(.1f,.2f,.3f,.4f));
            var settings=op.Settings with {Typography=op.Settings.Typography with
                {Text=compact?"A B\n\nO Q":string.Join("\n",Enumerable.Repeat("NewAge  OB",12)),
                    Size=46,Fit=false,LineSpacing=1.05},Palette=TypesetOperation.Preset(2)};
            using(var warm=new TypographyFieldCache())warm.Render(source,settings with
                {Typography=settings.Typography with{Text="O"}},true);
            Console.WriteLine($"Detail {(compact?"compact":"stress")}: {source.Width}x{source.Height}, {workers} workers");
            FEisel? baseline=null;
            foreach(var (name,split,legacy,max) in new (string,bool,bool,double?)[]{
                ("Legacy joined",false,true,null),("Legacy split",true,true,null),
                ("Adaptive joined",false,false,null),("Adaptive split",true,false,null),
                ("Max 16 split",true,false,16)})
            {
                using var cache=new TypographyFieldCache(split,false,legacy,max);
                var timer=System.Diagnostics.Stopwatch.StartNew();
                var result=cache.Render(source,settings,false);
                var total=timer.Elapsed.TotalMilliseconds;var m=cache.Milliseconds;
                Console.WriteLine($"{name}: raw {cache.OriginalPrimitiveCount}, expanded {cache.PrimitiveCount}, regions {cache.RegionCount}, samples {cache.FieldSamples}, acquire {m.Geometry:F2}, expand {m.Expansion:F2}, plan {cache.PartitionMilliseconds:F2}, nearest {cache.NearestMilliseconds:F2}, fill {cache.FillMilliseconds:F2}, field {m.Field:F2}, paint {m.Treatment:F2}, total {total:F2} ms");
                if(baseline is null)baseline=result;
                else
                {
                    double largest=0,sum=0;
                    for(int y=0;y<source.Height;y++)for(int x=0;x<source.Width;x++)
                    {
                        var a=baseline.m[y,x];var b=result.m[y,x];
                        double r=Math.Abs(a.r-b.r),g=Math.Abs(a.g-b.g),bl=Math.Abs(a.b-b.b),alpha=Math.Abs(a.a-b.a);
                        largest=Math.Max(largest,Math.Max(Math.Max(r,g),Math.Max(bl,alpha)));sum+=r+g+bl+alpha;
                    }
                    Console.WriteLine($"RGBA differences: max {largest:G6}, mean {sum/(4L*source.Width*source.Height):G6}");
                }
                // Stress legacy counts have a costly independent baseline run; for
                // repeatable comparative counts use the compact specimen or measure
                // the optimized stress configurations.
                if(compact || !legacy)
                {
                    using var diagnostic=new TypographyFieldCache(split,true,legacy,max);
                    diagnostic.Render(source,settings,false);
                    Console.WriteLine($"Counters: {diagnostic.ScanStatistics}");
                }
            }
            return 0;
        }
        finally
        {
            _Threading.Batch.batch=null;
            if(batch is not null){batch.Exit();batch.Complete?.Dispose();batch.Initiate.Dispose();}
        }
    }

    internal static int Run(string directory,int workers)
    {
        Directory.CreateDirectory(directory);
        _Threading.Batch? batch=null;
        try
        {
            if(workers>1)_Threading.Batch.batch=batch=new(workers);
            var source=new FEisel(640,360);
            source.Fill((x,y)=>
            {
                double r=Math.Sqrt(Math.Pow((x-320)/320d,2)+Math.Pow((y-180)/180d,2));
                return new rgba_f((float)(.035+.04*(1-r)),(float)(.045+.045*(1-r)),(float)(.10+.12*(1-r)),1);
            });
            using var op=new TypesetOperation();
            op.Text.Value="NewAge\nTypography";op.Size.Value=104;op.LineSpacing.Value=.92;
            using var cache=new TypographyFieldCache();
            var settings=op.Settings;
            for(int i=0;i<3;i++)
            {
                settings=settings with {Palette=TypesetOperation.Preset(i)};
                var result=cache.Render(source,settings,false);
                WorkingImage.SavePng(result,Path.Combine(directory,$"typography-{i}.png"));
                Console.WriteLine($"Preset {i}: geometry / expansion / field / treatment+composition ms: {cache.Milliseconds}; builds {cache.GeometryBuilds}/{cache.FieldBuilds}");
            }
            Console.WriteLine($"Isolated serial palette / composition ms: {cache.MeasureSeparateStages(source,settings)}");
            using var preview=new TypographyFieldCache();
            preview.Render(source,settings,true);
            Console.WriteLine($"Preview: {preview.Milliseconds}");
            // Headless inspector rendering; native window interaction remains a workstation smoke.
            string sourcePath=Path.Combine(directory,"source.png");
            WorkingImage.SavePng(source,sourcePath);
            using var panel=new ImagePanel(new CrystalPanelServices(),sourcePath);
            var typeset=panel.Inspector.Operations.OfType<TypesetOperation>().Single();
            typeset.Text.Value=op.Text.Value;typeset.Size.Value=op.Size.Value;
            panel.Inspector.Select(typeset);panel.Inspector.SelectTypesetPage(PathArtPage.Treatment);
            var until=Environment.TickCount64+30000;
            while(!panel.PreviewReady&&Environment.TickCount64<until){panel.AfterIdle();Thread.Sleep(15);}
            var plan=panel.Host.Layout.Suggest((1100,850)).Single();
            panel.Host.Layout.Arrange(plan,(0,0));
            using var bitmap=new SKBitmap(1100,850);
            using var canvas=new SKCanvas(bitmap);canvas.Clear(Ion.Obsidian);panel.Host.OnDraw(canvas);
            using var image=SKImage.FromBitmap(bitmap);using var data=image.Encode(SKEncodedImageFormat.Png,100);
            using var file=new FileStream(Path.Combine(directory,"studio.png"),FileMode.CreateNew);data.SaveTo(file);
            return 0;
        }
        finally
        {
            _Threading.Batch.batch=null;
            if(batch is not null){batch.Exit();batch.Complete?.Dispose();batch.Initiate.Dispose();}
        }
    }
}
