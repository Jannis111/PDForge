using Avalonia;
using Avalonia.ReactiveUI;
using PDForgeAPI.Preview.Webserver;
using System;
using System.Threading.Tasks;

namespace PDForgeAPI.Preview
{
    sealed class Program
    {
        [STAThread]
        public static async Task Main(string[] args)
        {
            // Start the Avalonia app after the web server has started
            var webServerTask = StartWebServerAsync();

            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);

            // Wait for the web server task to complete (if it hasn't already)
            await webServerTask;
        }

        public static async Task StartWebServerAsync()
        {
            // Use Task.Run to start the web server asynchronously
            await Task.Run(() => PreviewerWebserver.Start());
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
