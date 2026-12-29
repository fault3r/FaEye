
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using FaEye.App.ViewModels;
using FaEye.App.Views;
using FaEye.Application.Eye;
using FaEye.Infrastructure.Settings;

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
            var settingsStore = new JsonSettingsStore();

            var settings = settingsStore
                .LoadAsync()
                .GetAwaiter()
                .GetResult();

            var eyeApplication = new EyeApplication(settings);

            var eyeViewModel = new EyeViewModel(
                eyeApplication,
                settings);

            desktop.MainWindow = new MainWindow
            {
                DataContext = eyeViewModel
            };

            desktop.Exit += (_, _) =>
            {
                settingsStore
                    .SaveAsync(eyeViewModel.Settings)
                    .GetAwaiter()
                    .GetResult();

                eyeViewModel.Dispose();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
