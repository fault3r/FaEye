
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using FaEye.App.Controls.Eye;
using FaEye.App.Views;
using FaEye.Core.Eye;

namespace FaEye.App;

public partial class App : Avalonia.Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var settings = new EyeSettings();

            var eyeViewModel = new EyeViewModel(settings);

            desktop.MainWindow = new MainWindow
            {
                DataContext = eyeViewModel
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
