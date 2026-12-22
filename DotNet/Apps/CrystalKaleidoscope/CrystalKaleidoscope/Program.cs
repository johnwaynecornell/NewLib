using System.Diagnostics;
using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using SkiaSharp;

namespace CrystalKaleidoscope;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        const string help="CrystalKaleidoscope [--help]\n  --preview PATH [--palette NAME] [--pairs N] [--seed N] [--seconds N]\n  --studio-preview PATH (headless studio screenshot)\n  --benchmark (headless representative rendering)";
        if(args is ["--help"] or ["-h"]){Console.WriteLine(help);return 0;}
        try
        {
            if(args is ["--benchmark"]){Benchmark();return 0;}
            if(args.Length>=2 && args[0]=="--preview")
            {
                using var studio=new Studio();
                double seconds=0;
                for(int i=2;i<args.Length;i+=2)
                {
                    if(i+1>=args.Length)throw new ArgumentException(help);
                    switch(args[i])
                    {
                        case "--palette":studio.Settings.Palette.Value=Enum.Parse<Palette>(args[i+1],true);break;
                        case "--pairs":studio.Settings.Optics.Value=studio.Settings.Optics.Value with{MirrorPairs=int.Parse(args[i+1])};break;
                        case "--seed":studio.Settings.Seed.Value=int.Parse(args[i+1]);break;
                        case "--seconds":seconds=double.Parse(args[i+1],System.Globalization.CultureInfo.InvariantCulture);break;
                        default:throw new ArgumentException(help);
                    }
                }
                if(!double.IsFinite(seconds)||seconds<0||seconds>600)throw new ArgumentOutOfRangeException(nameof(seconds));
                studio.Advance(seconds);
                studio.Capture(args[1],1000,1000);return 0;
            }
            if(args is ["--studio-preview",var path])
            {
                using var previewPanel=new StudioPanel(new CrystalPanelServices());
                previewPanel.TogglePlay();
                var plan=previewPanel.Host.Layout.Suggest((1260,840)).Single();
                previewPanel.Host.Layout.Arrange(plan,(0,0));
                using var bmp=new SKBitmap(1260,840);
                using var canvas=new SKCanvas(bmp);
                previewPanel.Host.OnDraw(canvas);canvas.Flush();
                using var image=SKImage.FromBitmap(bmp);
                using var data=image.Encode(SKEncodedImageFormat.Png,100);
                using var stream=new FileStream(path,FileMode.CreateNew);data.SaveTo(stream);return 0;
            }
            if(args.Length!=0){Console.Error.WriteLine(help);return 2;}
            Application.Init([]);
            StudioPanel? panel=null;
            using var window=new CrystalPanelWindow(services=>panel=new StudioPanel(services),
                "CrystalKaleidoscope — Living Light",1260,840,new CrystalPanelWindowOptions
                {Background=StudioStyle.Ink,HandleCommand=key=>panel?.Handle(key)==true});
            return window.Run();
        }
        catch(Exception ex){Console.Error.WriteLine(ex.Message);return 1;}
    }
    private static void Benchmark()
    {
        using var studio=new Studio();
        foreach(var size in new[]{(800,600),(1280,720),(1920,1080)})
        {
            using var bitmap=new SKBitmap(size.Item1,size.Item2);
            using var canvas=new SKCanvas(bitmap);
            for(int i=0;i<5;i++){studio.Advance(1.0/30);studio.Draw(canvas,new(0,0,size.Item1,size.Item2));canvas.Flush();}
            using var process=Process.GetCurrentProcess();
            var cpuStart=process.TotalProcessorTime;
            var watch=Stopwatch.StartNew();
            const int frames=30;
            for(int i=0;i<frames;i++){studio.Advance(1.0/30);studio.Draw(canvas,new(0,0,size.Item1,size.Item2));canvas.Flush();}
            Console.WriteLine($"{size.Item1}x{size.Item2}: {watch.Elapsed.TotalMilliseconds/frames:F2} ms/frame elapsed, {(process.TotalProcessorTime-cpuStart).TotalMilliseconds/frames:F2} ms/frame process CPU (simulation + source + optics)");
        }
    }
}
