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
            dimensions = DefaultDimensions;
        }
        
        public Image()
        {
            dimensions = DefaultDimensions;
        }
        
        private SKImage LoadImageFromFilePath(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The specified image file was not found.", filePath);
            }

            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            if (extension != ".jpeg" && extension != ".png" && extension != ".webp")
            {
                throw new UnsupportedImageFormatException("Unsupported image format.");
            }

            using (var stream = File.OpenRead(filePath))
            {
                var image = SKImage.FromEncodedData(stream);
                if (image == null)
                {
                    throw new Exception("Unable to load the image from the file.");
                }

                return image;
            }
        }




        public SKImage LoadFromStream(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream), "Stream is null.");
            }

            if (!stream.CanRead)
            {
                throw new ArgumentException("Stream is not readable.", nameof(stream));
            }

            try
            {
                var image = SKImage.FromEncodedData(stream);

                if (image == null)
                {
                    throw new InvalidOperationException("Failed to load image from stream. The stream may contain invalid or unsupported data.");
                }

                return image;
            }
            catch (Exception ex)
            {
                throw new ReadStreamErrorException("An error occurred while reading from the stream.", ex);
            }
        }


        public IImageBuilder LoadFromByteArray(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0)
            {
                throw new ArgumentException("Image data is null or empty.");
            }

            try
            {
                using (var data = SKData.CreateCopy(imageData))
                {
                    var image = SKImage.FromEncodedData(data);
                    if (image == null)
                    {
                        throw new InvalidOperationException("Failed to create image from provided data. Data may be in an unsupported format or corrupted.");
                    }

                    this.skImage = image;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("An error occurred while loading the image.", ex);
            }

            return this;
        }
        
        public IImageBuilder SetDimensions(int x1, int y1, int x2, int y2)
        {
            var dpiScale = Dpi / 96f;
            var scaledWidth = (x2 - x1) * dpiScale;
            var scaledHeight = (y2 - y1) * dpiScale;

            dimensions = new SKRect(x1, y1, x1 + scaledWidth, y1 + scaledHeight);
            return this;
        }


        
        
        public override void Draw(SKCanvas canvas, float lastYPosition, float margin)
        {
            try
            {
                if (skImage == null)
                {
                    throw new FileNotFoundException("Image is not loaded.");
                }

                var dpiScale = Dpi / 96f;
                var scaledWidth = dimensions.Width * dpiScale;
                var scaledHeight = dimensions.Height * dpiScale;

                var destRect = new SKRect(
                    (dimensions.Left + margin) * dpiScale,
                    (lastYPosition + dimensions.Top) * dpiScale,
                    (dimensions.Left + margin + scaledWidth) * dpiScale,
                    (lastYPosition + dimensions.Top + scaledHeight) * dpiScale
                );

                canvas.DrawImage(skImage, destRect);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to draw image: " + ex.Message, ex);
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
