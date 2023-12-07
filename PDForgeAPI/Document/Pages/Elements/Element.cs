namespace PDForgeAPI.Document.Pages.Elements
{
    using SkiaSharp;

    public abstract class Element
    {
        public abstract void Draw(SKCanvas canvas, float lastYPosition, float margin);
        public abstract float GetLastY();
    }
}