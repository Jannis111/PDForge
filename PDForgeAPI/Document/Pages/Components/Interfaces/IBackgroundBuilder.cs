using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Components.Interfaces
{
    public interface IBackgroundBuilder
    {
        void SetBackgroundImage(SKImage image);
        void SetBackgroundColor(string hexCodeColor);

    }
}
