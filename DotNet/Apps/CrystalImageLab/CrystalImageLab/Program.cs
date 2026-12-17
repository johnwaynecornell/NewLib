using CrystalCatalystLibrary.net;
using CrystalSkia.net;

namespace CrystalImageLab;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args is ["--help"] or ["-h"])
        {
            Console.WriteLine("CrystalImageLab [IMAGE_PATH]");
            return 0;
        }
        if (args.Length > 1)
        {
            Console.Error.WriteLine("Usage: CrystalImageLab [IMAGE_PATH]");
            return 2;
        }
        Application.Init([]);
        ImagePanel? panel = null;
        using var window = new CrystalPanelWindow(
            services => panel = new ImagePanel(services, args.FirstOrDefault()),
            "CrystalImageLab — Ion", 1000, 720, new CrystalPanelWindowOptions
            {
                Background = Ion.Obsidian,
                Margins = new(12, 10, 12, 10),
                HandleCommand = key => panel?.Handle(key) == true
            });
        return window.Run();
    }
}
