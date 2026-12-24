using System.Globalization;
using System.Windows;
using System.Windows.Threading;

namespace Cocuyo.Prototypes.GlassDock;

/// <summary>Starts one prototype window: a dock variant or the scene shown behind it.</summary>
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        string mode = Option(args, "--mode") ?? "composition";
        double seconds = double.Parse(Option(args, "--seconds") ?? "30", CultureInfo.InvariantCulture);

        Window window;
        switch (mode)
        {
            case "composition": window = new CompositionDockWindow(); break;
            case "system": window = new SystemBackdropDockWindow(); break;
            case "translucent": window = new TranslucentDockWindow(); break;
            case "scene": window = new SceneWindow(moving: false); break;
            case "moving-scene": window = new SceneWindow(moving: true); break;
            default:
                Console.Error.WriteLine($"Unknown mode: {mode}");
                return 2;
        }

        var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };

        // Every run ends by itself so that a prototype is never left on screen.
        var exit = new DispatcherTimer { Interval = TimeSpan.FromSeconds(seconds) };
        exit.Tick += (_, _) => { exit.Stop(); window.Close(); };
        exit.Start();

        return app.Run(window);
    }

    private static string? Option(string[] args, string name)
    {
        int index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }
}
