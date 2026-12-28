using CrystalImageLab.Operations;
using CrystalSkia.net;
using Lightning;
using NewLib;
using SkiaSharp;

namespace CrystalImageLab;

/// <summary>Headless reproducible artistic and computational specimens using the production pipeline.</summary>
internal static class PathArtDemonstration
{
    internal static int Run(string directory,int workers)
    {
        Directory.CreateDirectory(directory);
        _Threading.Batch? batch=null;
        try
        {
            if(workers>1)_Threading.Batch.batch=batch=new(workers);
            const int w=400,h=320;
            var source=new FEisel(w,h);
            source.Fill((x,y)=>
            {
                double u=(x-w/2d)/h,v=(y-h/2d)/h,r=Math.Sqrt(u*u+v*v),a=Math.Atan2(v,u);
                double f=.5+.5*Math.Sin(22*r+2*Math.Cos(8*a));
                double fade=Math.Exp(-r*r*5);
                return new rgba_f((float)(.015+.08*f*fade),(float)(.024+.07*f*fade),(float)(.06+.13*f*fade),1);
            });
            var dark=new FEisel(w,h);dark.Fill((_,_)=>new rgba_f(.012f,.018f,.035f,1));
            using var op=new TypesetOperation();
            var settings=op.Settings;
            var metal=new PaletteDefinition([new(-9,new(.12,.035,.01,0)),new(-3,new(.3,.12,.02,.1)),
                new(0,new(1.1,.78,.29,1)),new(1.5,new(.21,.07,.025,1)),new(4,new(.95,.56,.14,1)),
                new(8,new(1.4,.95,.55,1)),new(14,new(.18,.28,.21,1)),new(24,new(.05,.18,.11,1))],
                -9,24,PaletteBoundary.Transparent,PaletteBoundary.Hold);
            var curve=new PaletteDefinition([new(-12,new(.04,.13,.4,0)),new(-5,new(.3,.1,.9,.35)),
                new(-1.6,new(.1,.9,1,.9)),new(0,new(1.2,.95,1.3,1))],-12,0,PaletteBoundary.Transparent);
            var cases=new[]
            {
                ("rosette","Luminous radial",0,PathInterpretation.Silhouette,TypesetOperation.Preset(1),.82,1d,dark),
                ("botanical","Metallic botanical",6,PathInterpretation.Silhouette,metal,.82,1d,dark),
                ("spiral","Centerline spiral",5,PathInterpretation.Centerline,curve,.88,.7,dark),
                ("medallion","Compound silhouette",8,PathInterpretation.Silhouette,TypesetOperation.Preset(0),.82,.75,dark),
                ("crystal","Lattice on polar wave",10,PathInterpretation.Silhouette,metal,.83,1.2,source),
                ("lissajous","Mathematical centerline",11,PathInterpretation.Centerline,curve,.86,.65,source)
            };
            using var sheet=new SKBitmap(3*w,2*(h+30));using var canvas=new SKCanvas(sheet);
            canvas.Clear(Ion.Graphite);
            using var face=new AnsiSkiaRenderer{FontFamily=Ion.Family}.GetTypeface(Ion.Family);
            using var font=new SKFont(face,17);using var paint=new SKPaint{Color=SKColors.White,IsAntialias=true};
            for(int i=0;i<cases.Length;i++)
            {
                var (name,label,index,interpretation,palette,size,paletteScale,background)=cases[i];
                using var cache=new TypographyFieldCache();
                var s=settings with{Svg=new(SvgSpecimens.All[index].Markup,size,interpretation,0,TextAnchor.Center),
                    Palette=palette,PaletteScale=paletteScale};
                var result=cache.Render(background,s,false);
                var path=Path.Combine(directory,name+".png");
                WorkingImage.SavePng(result,path);
                using var bitmap=SKBitmap.Decode(path);
                int x=i%3*w,y=i/3*(h+30);
                canvas.DrawText(label,x+10,y+21,SKTextAlign.Left,font,paint);canvas.DrawBitmap(bitmap,x,y+30);
                Console.WriteLine($"{name}: {cache.PrimitiveCount} edges, {cache.RegionCount} regions, {cache.FieldSamples} samples; nearest {cache.NearestMilliseconds:F2} ms, fill {cache.FillMilliseconds:F2} ms; stages {cache.Milliseconds}");
            }
            using(var data=sheet.Encode(SKEncodedImageFormat.Png,100))
            using(var file=new FileStream(Path.Combine(directory,"path-art.png"),FileMode.CreateNew))data.SaveTo(file);

            // Equivalent geometry, treatment and sampling size across interpretation and scale.
            foreach(int index in new[]{0,8,9,11})
            foreach(double scale in new[]{.35,2d})
            foreach(var interpretation in Enum.GetValues<PathInterpretation>())
            {
                using var cache=new TypographyFieldCache();
                var s=settings with{Svg=new(SvgSpecimens.All[index].Markup,.85,interpretation,0,TextAnchor.Center),
                    Palette=TypesetOperation.Preset(0),PaletteScale=scale};
                cache.Render(dark,s,false);
                Console.WriteLine($"Compare {SvgSpecimens.All[index].Name}, {interpretation}, scale {scale}: {cache.PrimitiveCount} edges, {cache.RegionCount} regions, {cache.FieldSamples} samples; nearest {cache.NearestMilliseconds:F2} ms; fill {cache.FillMilliseconds:F2} ms; field {cache.Milliseconds.Field:F2} ms");
            }

            string sourcePath=Path.Combine(directory,"source.png");
            WorkingImage.SavePng(source,sourcePath);
            using var panel=new ImagePanel(new CrystalPanelServices(),sourcePath);
            var pathArt=panel.Inspector.Operations.OfType<TypesetOperation>().Single();
            panel.Inspector.Select(pathArt);panel.Inspector.SelectTypesetPage(PathArtPage.Svg);
            panel.Inspector.SetSvg(SvgSpecimens.All[0].Markup);
            pathArt.SvgSize.Value=.82;pathArt.Treatment.Value=TypesetOperation.Preset(1);
            long until=Environment.TickCount64+30000;
            while(!panel.PreviewReady&&Environment.TickCount64<until){panel.AfterIdle();Thread.Sleep(15);}
            if(!panel.PreviewReady)throw new InvalidOperationException("Path Art preview did not complete.");
            DrawStudio("svg-studio.png");
            panel.Inspector.ShowSpecimens();
            DrawStudio("svg-specimens.png");
            return 0;

            void DrawStudio(string name)
            {
                var plan=panel.Host.Layout.Suggest((1100,820)).Single();panel.Host.Layout.Arrange(plan,(0,0));
                using var bmp=new SKBitmap(1100,820);using var c=new SKCanvas(bmp);
                c.Clear(Ion.Obsidian);panel.Host.OnDraw(c);
                using var data=bmp.Encode(SKEncodedImageFormat.Png,100);
                using var stream=new FileStream(Path.Combine(directory,name),FileMode.CreateNew);data.SaveTo(stream);
            }
        }
        finally
        {
            _Threading.Batch.batch=null;
            if(batch is not null){batch.Exit();batch.Complete?.Dispose();batch.Initiate.Dispose();}
        }
    }
}
