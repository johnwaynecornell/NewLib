using CrystalCatalystLibrary.net;
using CrystalSkia.net;
using Lightning;

namespace CrystalImageLab;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        const string usage = "CrystalImageLab [IMAGE_PATH] [--workers N]";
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
        var previousBatch = _Threading.Batch.batch;
        _Threading.Batch? owned = null;
        try
        {
            if (workers > 1 && previousBatch is null)
                _Threading.Batch.batch = owned = new _Threading.Batch(workers);
            using var window = new CrystalPanelWindow(
                services => panel = new ImagePanel(services, path),
                "CrystalImageLab — Ion", 1000, 720, new CrystalPanelWindowOptions
                {
                    Background = Ion.Obsidian,
                    Margins = new(12, 10, 12, 10),
                    HandleCommand = key => panel?.Handle(key) == true
                });
            return window.Run();
        }
        finally
        {
            if (owned is not null)
            {
                _Threading.Batch.batch = previousBatch;
                owned.Exit();
                owned.Complete?.Dispose();
                owned.Initiate.Dispose();
            }
        }
    }
}
