using PDForgeAPI.Document.Exceptions.Image;
using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Elements
{
    public class Image : Element, IImageBuilder
    {
        public SKRect dimensions;

        internal SKImage skImage;
        internal Alignment alignment;
        internal bool positionSet = false;
        public float lastYPosition { get; private set; }
        private float originalWidth;
        private float originalHeight;
        internal float aspectRatio;
        internal int dpi { get; set; } = 96;

        public static int DefaultDpi = 96;
        internal readonly float defaultWidth = 300;

        internal const int MaxResolution = 5000 * 5000;

        public Image(string filePath)
        {
            skImage = ImageLoader.LoadImageFromFilePath(filePath);
            CheckResolution();
            SetInitialDimensions();
        }

        public Image(Stream stream)
        {
            skImage = ImageLoader.LoadFromStream(stream);
            CheckResolution();
            SetInitialDimensions();
        }

        public Image(byte[] byteArray)
        {
            skImage = ImageLoader.LoadFromByteArray(byteArray);
            CheckResolution();
            SetInitialDimensions();
        }

        public Image(SKImage image)
        {
            skImage = image;
            CheckResolution();
        }

        private void SetInitialDimensions()
        {
            if (skImage != null)
            {
                originalWidth = skImage.Width;
                originalHeight = skImage.Height;
                aspectRatio = originalWidth / originalHeight;

                float defaultWidth = 300;
                float defaultHeight = defaultWidth / aspectRatio;

                dimensions = new SKRect(0, 0, defaultWidth, defaultHeight);
            }
        }

        private void CheckResolution()
        {
            if (skImage != null)
            {
                int imageResolution = skImage.Width * skImage.Height;
                if (imageResolution > MaxResolution)
                {
                    throw new Exception($"Image resolution is too high. Maximum allowed resolution is {MaxResolution} pixels.");
                }
            }
        }

        public IImageBuilder SetDimensions(int x1, int y1, int x2)
        {
            var dpiScale = 96f / dpi;
            var scaledWidth = (x2 - x1) * dpiScale;

            var scaledHeight = scaledWidth / aspectRatio;

            dimensions = new SKRect(0, 0, x1 + scaledWidth, y1 + scaledHeight);
            return this;
        }

        public IImageBuilder SetAbsoluteDimensions(int x1, int y1, int x2, int y2)
        {
            dimensions = new SKRect(0, 0, x2 - x1, y2 - y1);
            return this;
        }

        public void Draw(SKCanvas canvas, float lastYPosition, float margin)
        {
            try
            {
                if (skImage == null)
                {
                    throw new FileNotFoundException("Image is not loaded.");
                }

                var dpiScale = 96f / dpi;
                var scaledWidth = dimensions.Width * dpiScale;
                var scaledHeight = dimensions.Height * dpiScale;

                var canvasWidth = canvas.LocalClipBounds.Width;
                var canvasHeight = canvas.LocalClipBounds.Height;

                if (scaledWidth > canvasWidth || scaledHeight > canvasHeight)
                {
                    throw new ImageExceedsDocumentBoundsException("Width of image: " + scaledWidth + "\n Height of image: " + scaledHeight + "\n Width of document " + canvasWidth + "\n Height of document" + canvasHeight);
                }

                float xPosition, yPosition;

                if (positionSet)
                {
                    xPosition = dimensions.Left;
                    yPosition = dimensions.Top;
                }
                else
                {
                    xPosition = margin;

                    switch (alignment)
                    {
                        case Alignment.Center:
                            xPosition = (canvasWidth - scaledWidth) / 2;
                            break;
                        case Alignment.Right:
                            xPosition = canvasWidth - scaledWidth - margin;
                            break;
                        case Alignment.Left:
                        default:
                            xPosition = margin;
                            break;
                    }

                    xPosition = Math.Max(xPosition, margin);
                    xPosition = Math.Min(xPosition, canvasWidth - scaledWidth - margin);

                    yPosition = lastYPosition + margin;
                }

                var drawRect = new SKRect(
                    xPosition,
                    yPosition,
                    xPosition + scaledWidth,
                    yPosition + scaledHeight
                );
                canvas.DrawImage(skImage, drawRect);

                this.lastYPosition = yPosition + scaledHeight*1.1f;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to draw image: " + ex.Message, ex);
            }
        }

        public void Draw(SKCanvas canvas, SKRect container)
        {
            try
            {
                if (skImage == null)
                {
                    throw new FileNotFoundException("Image is not loaded.");
                }

                float containerAspectRatio = container.Width / container.Height;
                float scaledWidth, scaledHeight;

                if (aspectRatio > containerAspectRatio)
                {
                    scaledWidth = container.Width;
                    scaledHeight = scaledWidth / aspectRatio;
                }
                else
                {
                    scaledHeight = container.Height;
                    scaledWidth = scaledHeight * aspectRatio;
                }

                float xPosition = container.Left + (container.Width - scaledWidth) / 2;
                float yPosition = container.Top + (container.Height - scaledHeight) / 2;

                var drawRect = new SKRect(
                    xPosition,
                    yPosition,
                    xPosition + scaledWidth,
                    yPosition + scaledHeight
                );

                canvas.DrawImage(skImage, drawRect);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to draw image in the specified container: " + ex.Message, ex);
            }
        }


        public float GetLastY()
        {
            return lastYPosition;
        }

        public float CalculateHeight(float width)
        {
            // Save old y position
            var savedHeight = this.lastYPosition;

            // Draw the image on a temporary canvas to see height
            using (var tempBitmap = new SKBitmap(10000, 10000))
            {
                using(var tempCanvas = new SKCanvas(tempBitmap))
                {
                    Draw(tempCanvas, 0, 0);
                }
            }

            // Restore old y position
            var requiredHeight = this.lastYPosition;
            this.lastYPosition = savedHeight;

            return requiredHeight * 1.25f;
        }

        public float Render(SKCanvas canvas, float currentVerticalPosition, float margin)
        {
            Draw(canvas, currentVerticalPosition, margin);
            return GetLastY();
        }

        public IImageBuilder SetDpi(int dpi)
        {
            this.dpi = dpi;
            return this;
        }

        public IImageBuilder SetPosition(float x, float y)
        {
            float width = dimensions.Width;
            float height = dimensions.Height;

            dimensions = new SKRect(x, y, x + width, y + height);
            positionSet = true;
            return this;
        }


        public IImageBuilder SetAlignment(Alignment alignment)
        {
            this.alignment = alignment;
            return this;
        }
    }
}
