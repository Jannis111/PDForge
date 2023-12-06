namespace PDForgeAPI.Document.Pages.Components
{
    using PDForgeAPI.Document.Interfaces;
    using PDForgeAPI.Utility;
    using SkiaSharp;
    public class Background : IBackgroundBuilder
    {
        public SKColor color { get; set; } = SKColors.White;

        public SKImage image { get; set; }

        public void SetBackgroundImage(string imagePath)
        {
            string extension = Path.GetExtension(imagePath)?.ToLowerInvariant();

            Console.WriteLine(extension);
            
            if (!(extension == ".jpg" || extension == ".png" || extension == ".jpeg"))
            {
                throw new ArgumentException("De imagepath leidt naar een bestandt dat geen image is.");
            }
           
            SKBitmap bitmap = SKBitmap.Decode(imagePath);
           this.image = SKImage.FromBitmap(bitmap);
           
            
        }


        public void SetBackgroundColor(string hexCodeColor) {
           this.color = Colors.ToSKColor(hexCodeColor);
            
        }
    }
}

