namespace PDForgeAPI.Document.Pages.Components
{
    using PDForgeAPI.Document.Interfaces;
    using SkiaSharp;
    public class Background : IBackgroundBuilder
    {
        public SKColor color { get; set; } = SKColors.White;

        public SKImage image { get; set; }

        public Background SetBackgroundIamge(string imagePath)
        {
            return null;
        }
    }
}

