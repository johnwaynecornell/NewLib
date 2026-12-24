using CrystalImageLab.Operations;
using CrystalSkia.net;
using Lightning;
using NewLib;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Window-free reproducible artistic specimen and phase timings.</summary>
internal static class TypographySpecimen
{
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
            panel.Inspector.Select(typeset);panel.Inspector.SelectTypesetPage(2);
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
