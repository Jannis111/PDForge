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

           // if (File.Exists(imagePath)) { 
             //   throw new ArgumentException("There is no image on the given path.");
            //}
                if (!(extension == ".jpg" || extension == ".png" || extension == ".jpeg"))
            {
                throw new ArgumentException("The image path leads to a file that is not an image.");
            }

            SKImage temporaryImage = SKImage.FromEncodedData(imagePath);
                this.image = temporaryImage;
            
          
           
            
        }


        public void SetBackgroundColor(string hexCodeColor) {
           this.color = Colors.ToSKColor(hexCodeColor);
            
        }
    }
}

