using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Elements
{
    public class Image : Element
    {
        private int width;

        private int height;

        private int alignment;

        public float CalculateHeight(float width)
        {
            throw new NotImplementedException();
        }

        public void Draw(SKCanvas canvas, float lastYPosition, float margin)
        {
            throw new NotImplementedException();
        }

        public void Draw(SKCanvas canvas, SKRect container)
        {
            throw new NotImplementedException();
        }

        public float GetLastY()
        {
            throw new NotImplementedException();
        }
    }
}
