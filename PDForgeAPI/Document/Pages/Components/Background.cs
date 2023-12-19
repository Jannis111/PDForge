namespace PDForgeAPI.Document.Pages.Components
{
    using PDForgeAPI.Document.Pages.Components.Interfaces;
    using PDForgeAPI.Utility;
    using SkiaSharp;
    public class Background : IBackgroundBuilder
    {
        public SKColor color { get; set; } = SKColors.White;

        public SKImage? image { get; set; }

        public void SetBackgroundColor(string hexCodeColor)
        {
            this.color = Colors.ToSKColor(hexCodeColor);

        }

        public void SetBackgroundImage(SKImage image)
        {
            this.image = image;
        }

        public void SetBackgroundImage(SKImage image, double opacity)
        {
            // Create an SKBitmap to draw the image with the desired opacity with the background color as background
            SKBitmap bitmap = new SKBitmap(image.Width, image.Height);
            using (SKCanvas canvas = new SKCanvas(bitmap))
            {
                // Create a paint object with the desired opacity
                SKPaint paint = new SKPaint
                {
                    // The background color is based on the existing background color
                    Color = new SKColor(this.color.Red, this.color.Blue, this.color.Green, (byte)(opacity * 255)),
                    FilterQuality = SKFilterQuality.High,
                };

                canvas.DrawImage(image, new SKRect(0, 0, image.Width, image.Height), paint);

                paint.Dispose();
            }

            SKImage resultImage = SKImage.FromBitmap(bitmap);

            bitmap.Dispose();

            this.image = resultImage;
        }
    }
}

