namespace PDForgeAPI.Document.Pages.Components
{
    using PDForgeAPI.Document.Pages.Components.Interfaces;
    using PDForgeAPI.Utility;
    using SkiaSharp;
    public class Background : IBackgroundBuilder
    {
        public SKColor color { get; set; } = SKColors.White;

        public SKImage? image { get; set; }

        public void SetBackgroundImage(SKImage image)
        {
            this.image = image;
        }



        public void SetBackgroundColor(string hexCodeColor)
        {
            this.color = Colors.ToSKColor(hexCodeColor);

        }
    }
}

