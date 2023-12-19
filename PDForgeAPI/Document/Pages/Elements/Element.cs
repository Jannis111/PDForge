namespace PDForgeAPI.Document.Pages.Elements
{
    using SkiaSharp;

    public interface Element
    {
        public void Draw(SKCanvas canvas, float lastYPosition, float margin);
        public void Draw(SKCanvas canvas, SKRect container);
        public float GetLastY();
        public float CalculateHeight(float width);

        public float Render(SKCanvas canvas, float currentVerticalPosition, float margin);
    }
}