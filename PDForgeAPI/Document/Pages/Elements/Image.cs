using PDForgeAPI.Document.Exceptions.Image;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Elements
{
    public class Image : Element, IImageBuilder
    {
        public SKRect dimensions;
        
        private SKImage skImage;
        private Alignment alignment;
        private bool isInline;
        public int lastYPosition;

        public float Quality { get; set; } = 100;
        public int Dpi { get; set; } = 96;
        
        public static float DefaultQuality  = 100;
        public static int DefaultDpi = 96;
        public static SKRect DefaultDimensions = new SKRect(0, 0, 60, 60);

        public Image(string filePath)
        {
            skImage = LoadImageFromFilePath(filePath);
        }
        
        private SKImage LoadImageFromFilePath(string filePath)
        {
            using (var data = SKData.Create(filePath))
            {
                SKImage image = SKImage.FromEncodedData(data);
                if (image == null)
                    throw new Exception("Unable to load the image.");
                else
                {
                    return image;
                }
            }
        }

        public SKImage LoadFromStream(Stream stream)
        {
            if (stream == null)
            {
                throw new ReadStreamErrorException("Stream is empty");
            }
                SKImage image = SKImage.FromEncodedData(stream);
                return image;
            
        }

        public SKImage LoadFromByteArray(byte[] array)
        {
            throw new NotImplementedException();
        }

        public IImageBuilder SetDimensions(int x1, int y1, int x2, int y2)
        {
            dimensions = new SKRect(x1, y1, x2, y2);
            return this;
        }

        public Image()
        {
            
        }
        
        public override void Draw(SKCanvas canvas, float lastYPosition, float margin)
        {
            if (skImage != null)
            {
                var dpiScale = Dpi / 96f;
                var destRect = new SKRect(
                    (dimensions.Left + margin) * dpiScale,
                    (lastYPosition + dimensions.Top) * dpiScale,
                    (dimensions.Right + margin) * dpiScale,
                    (lastYPosition + dimensions.Bottom) * dpiScale
                );

                canvas.DrawImage(skImage, destRect);
            }
            else
            {
                throw new Exception();
            }
        }

        public float GetLastY()
        {
            return lastYPosition;
        }

        public IImageBuilder SetQuality(float imageQuality)
        {
            this.Quality = imageQuality;
            return this;
        }

        public IImageBuilder SetDpi(int dpi)
        {
            this.Dpi = dpi;
            return this;
        }

        public IImageBuilder SetPosition(float x, float y)
        {
            float width = dimensions.Width;
            float height = dimensions.Height;

            dimensions = new SKRect(x, y, x + width, y + height);
            return this;
        }

        public IImageBuilder SetAlignment(Alignment alignment)
        {
            this.alignment = alignment;
            return this;
        }

        public IImageBuilder SetInline()
        {
            isInline = true;
            return this;
        }
    }
}
