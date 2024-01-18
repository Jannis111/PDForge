using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PDForgeAPI.Preview.ViewModels;
using PDForgeAPI.Preview.Views;
using PDForgeAPI.Preview.Webserver;

namespace PDForgeAPI.Preview;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var viewModel = new MainWindowViewModel();

            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel,
            };

            PreviewerWebserver.viewObject = viewModel;
        }

        base.OnFrameworkInitializationCompleted();
    }
}