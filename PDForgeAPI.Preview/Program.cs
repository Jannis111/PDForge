using Avalonia;
using Avalonia.ReactiveUI;
using PDForgeAPI.Preview.Webserver;
using System;

namespace PDForgeAPI.Preview
{
    sealed class Program
    {

        [STAThread]
        public static void Main(string[] args)
        {
            PreviewerWebserver.Start();

            // Start the Avalonia app after the web server has started
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace()
                .UseReactiveUI();
        }
    }
}
