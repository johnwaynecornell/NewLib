using CrystalCatalystLibrary.net;
using CrystalSkia.net;

namespace CrystalImageLab;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        const string usage = "CrystalImageLab [IMAGE_PATH] [--workers N]\nCrystalImageLab --typography-specimen NEW_OUTPUT_DIRECTORY [WORKERS]\nCrystalImageLab --typography-regions [WORKERS]\nCrystalImageLab --typography-detail [WORKERS] [--compact]\nCrystalImageLab --path-art-specimen NEW_OUTPUT_DIRECTORY [WORKERS]\nCrystalImageLab --path-art-fill NEW_OUTPUT_DIRECTORY [WORKERS]";
        if(args.Length is 2 or 3 && args[0]=="--path-art-fill")
        {
            int count=0;
            if(args.Length==3&&(!int.TryParse(args[2],out count)||count is <0 or >64)){Console.Error.WriteLine(usage);return 2;}
            return FillClassificationSpecimen.Run(args[1],count);
        }
        if(args.Length is 2 or 3 && args[0]=="--path-art-specimen")
        {
            int count=0;
            if(args.Length==3&&(!int.TryParse(args[2],out count)||count is <0 or >64)){Console.Error.WriteLine(usage);return 2;}
            return PathArtDemonstration.Run(args[1],count);
        }
        if(args.Length is 2 or 3 && args[0]=="--typography-specimen")
        {
            int count=0;
            if(args.Length==3&&(!int.TryParse(args[2],out count)||count is <0 or >64)){Console.Error.WriteLine(usage);return 2;}
            return TypographySpecimen.Run(args[1],count);
        }
        if(args.Length is 1 or 2 && args[0]=="--typography-regions")
        {
            int count=0;
            if(args.Length==2&&(!int.TryParse(args[1],out count)||count is <0 or >64)){Console.Error.WriteLine(usage);return 2;}
            return TypographySpecimen.CompareRegions(count);
        }
        if(args.Length is >=1 and <=3 && args[0]=="--typography-detail")
        {
            int count=0;
            if((args.Length>=2&&(!int.TryParse(args[1],out count)||count is <0 or >64)) || (args.Length==3&&args[2]!="--compact")){Console.Error.WriteLine(usage);return 2;}
            return TypographySpecimen.CompareDetail(count,args.Length==3);
        }
        if (args is ["--help"] or ["-h"])
        {
            Console.WriteLine(usage + "\nDefault: serial execution. Opt in to Lightning row slicing with --workers (1–64).");
            return 0;
        }
        string? path = null;
        int workers = 0;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--workers")
            {
                if (workers != 0 || i + 1 >= args.Length || !int.TryParse(args[++i], out workers) || workers is < 1 or > 64)
                {
                    Console.Error.WriteLine(usage);
                    return 2;
                }
                continue;
            }
            if (args[i].StartsWith("--") || path is not null)
            {
                Console.Error.WriteLine(usage);
                return 2;
            }
            path = args[i];
        }
        Application.Init([]);
        ImagePanel? panel = null;
        using var window = new CrystalPanelWindow(
            services => panel = new ImagePanel(services, path, workers),
            "CrystalImageLab — Ion", 1000, 720, new CrystalPanelWindowOptions
            {
                Background = Ion.Obsidian,
                Margins = new(12, 10, 12, 10),
                HandleCommand = key => panel?.Handle(key) == true
            });
        return window.Run();
    }
}
