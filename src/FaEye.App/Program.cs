
using System;
using Avalonia;

namespace FaEye.App;

sealed class Program
{
    [STAThread]
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder
            .Configure<App>()
            .UseWayland()
            .UseSkia()
            .UseHarfBuzz()
            .WithInterFont()
            .LogToTrace();
    }
}
