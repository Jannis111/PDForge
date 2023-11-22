namespace PDForgeAPI.API.Document.Pages.Elements
{
    using SkiaSharp;

    public abstract class Element
    {
        public abstract void Draw(SKCanvas canvas);
    }
}