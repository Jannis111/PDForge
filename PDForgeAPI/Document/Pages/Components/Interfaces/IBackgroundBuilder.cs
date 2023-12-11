using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Components.Interfaces
{
    public interface IBackgroundBuilder
    {
        void SetBackgroundImage(SKImage image);

        void SetBackgroundImage(SKImage image, float opacity);

        void SetBackgroundColor(string hexCodeColor);

    }
}
