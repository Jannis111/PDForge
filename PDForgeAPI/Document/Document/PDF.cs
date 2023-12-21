using System.Drawing;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;
using PDFiumSharp;



using System.Collections.Generic;
using System.Drawing.Imaging;


namespace PDForgeAPI.Document.Document
{
    public class PDF : IPDFBuilder
    {

        internal int nPages = 0;

        private const float cmConvert = 28.3464566929f;

        private const int inchConvert = 72;

        internal float width = (float)8.3 * inchConvert;

        internal float height = (float)11.7 * inchConvert;

        internal string name = "untitled";

        internal SKDocument document;

        internal float margin = 72;

        internal Stream stream;

        internal IDocumentCreator documentCreator = new DocumentCreator();

        internal IDocumentCloser documentCloser = new DocumentCloser();

        internal object defaultHeaderConfig;

        internal Action<IHeaderBuilder> header;

        internal Background backgroundBuilder = new();
        internal Action<IFooterBuilder> footer;

        internal PDFiumBitmap pdfiumBitmap;

        public IPDFBuilderBase SetDocumentName(string name)
        {
            name = name.Replace(' ', '_');

            this.name = name;

            return this;
        }

        public IPDFBuilderBase AddPage(Action<IPageBuilder> action)
        {
            nPages++;
            document ??= CreateDocument();
            var canvas = document.BeginPage(width, height);
            var pageBuilder = new Page(canvas, margin);
            pageBuilder.pageNumber = nPages;

            if (header != null)
            {
                pageBuilder.defaultHeader = header;
            }

            if (footer != null)
            {
                pageBuilder.defaultFooter = footer;
            }

            pageBuilder.SetBackground(backgroundBuilder);
            action(pageBuilder);
            pageBuilder.Render();
            document.EndPage();

            return this;
        }


        public IPDFBuilderBase SetDimensions(float width, float height, Unit unit)
        {
            switch (unit)
            {
                case Unit.CM:
                    this.width = width * cmConvert;
                    this.height = height * cmConvert;
                    break;
                case Unit.INCH:
                    this.width = width * inchConvert;
                    this.height = height * inchConvert;
                    break;
            }

            return this;
        }

        internal void CloseDocument()
        {
            if (nPages == 0)
            {
                throw new InvalidOperationException("No pages added to document");
            }

            documentCloser.CloseDocument(document);
        }

        public IPDFBuilderBase SetMargins(float margin, Unit unit)
        {
            var marginInPoints = CalculateMargin(margin, unit);
            if (marginInPoints * 2 <= width && marginInPoints * 2 <= height)
            {
                this.margin = marginInPoints;
            }
            else
            {
                throw new ArgumentException(
                    "Margin is too big for this page, change the margin or the dimensions of this page!");
            }

            return this;
        }

        private float CalculateMargin(float margin, Unit unit)
        {
            return unit switch
            {
                Unit.CM => margin * cmConvert,
                Unit.INCH => margin * inchConvert,
                _ => 0
            };
        }

        private SKDocument CreateDocument()
        {
            SKDocumentPdfMetadata metadata = new()
            {
                Title = name,
                Creation = DateTime.Now
            };

            stream = new MemoryStream();

            return documentCreator.CreateDocument(stream, metadata);
        }


        public IPDFBuilderBase SetDefaultHeader(Action<IHeaderBuilder> headerAction)
        {
            //Create temporary header object to check wich margin was submitted by user trough the lambda action
            Header tempHeader = new Header();
            headerAction(tempHeader);

            //Check the margin of the header to make sure it fits on the page
            if (tempHeader.margin > height)
            {
                throw new ArgumentException("Footeer margin is too big for this page");

            }

            //Save lambda for reuse when adding pages
            this.header = headerAction;
            return this;
        }

        public IPDFBuilderBase SetDefaultFooter(Action<IFooterBuilder> footerAction)
        {
            //Create temporary footer object to check wich margin was submitted by user trough the lambda action
            Footer tempFooter = new Footer(1);
            footerAction(tempFooter);

            //Check the margin of the footer to make sure it fits on the page
            if (tempFooter.upperMargin > height)
            {
                throw new ArgumentException("Margin is too big for this page");

            }

            //Save lambda for reuse when adding pages
            this.footer = footerAction;
            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(string imagePath)
        {
            backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadImageFromFilePath(imagePath));

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(Stream imageStream)
        {
            backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadFromStream(imageStream));

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(byte[] imageByteArray)
        {
            backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadFromByteArray(imageByteArray));

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(string imagePath, double opacity)
        {
            backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadImageFromFilePath(imagePath), opacity);

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(Stream imageStream, double opacity)
        {
            backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadFromStream(imageStream), opacity);

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(byte[] imageByteArray, double opacity)
        {
            backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadFromByteArray(imageByteArray), opacity);

            return this;
        }

        public IPDFBuilderBase SetBackgroundColor(string hexCodeColor)
        {
            backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundColor(hexCodeColor);
            return this;
        }

        public void SaveToFilePath(string filePath)
        {
            filePath = Path.Combine(filePath, name + ".pdf");

            if (Path.Exists(filePath))
            {
                throw new IOException($"File already exists for filepath: {filePath}");
            }

            CloseDocument();

            using var fileStream = File.Create(filePath);
            // Reset the position of the stream to the beginning
            stream.Seek(0, SeekOrigin.Begin);

            // Copy the content of the existing stream to the file stream
            stream.CopyTo(fileStream);

            stream.Close();
            stream.Dispose();
        }

        public void SaveToStream(Stream destinationStream)
        {
            CloseDocument();

            if (destinationStream == null)
                throw new ArgumentNullException(nameof(destinationStream));

            // Reset the position of the source stream to the beginning
            stream.Seek(0, SeekOrigin.Begin);

            // Copy the contents of the source stream to the destination stream
            stream.CopyTo(destinationStream);

            stream.Close();
            stream.Dispose();
        }

        public Stream SaveAsStream()
        {
            CloseDocument();

            return stream;
        }

        public byte[] SaveAsByteArray()
        {
            CloseDocument();

            var byteArray = ((MemoryStream)stream).ToArray();

            stream.Close();
            stream.Dispose();

            return byteArray;
        }

        // public Image byteArrayToImage(byte[] byteArray)
        // {
        //     using (var document = PdfDocument.Load(byteArray))
        //     {
        //         var dpiX = 96;
        //         var dpiY = 96;
        //
        //         int pageCount = document.PageCount;
        //         var pageImages = new List<System.Drawing.Bitmap>();
        //
        //         for (int pageIndex = 0; pageIndex < pageCount; pageIndex++)
        //         {
        //             var pdfPage = document.GetPage(pageIndex + 1);
        //             int width = (int)(pdfPage.Width * dpiX / 72);
        //             int height = (int)(pdfPage.Height * dpiY / 72);
        //             var pdfiumBitmap = pdfPage.Render(width, height);
        //             var systemBitmap = ConvertPdfiumBitmapToSystemBitmap(pdfiumBitmap);
        //             
        //             pageImages.Add(systemBitmap);
        //         }
        //
        //         Image finalImage = ConcatenateImages(pageImages); // Implement this method
        //
        //         return finalImage;
        //     }
        // }

        public void ConvertBytearraytoBitmap(byte[] byteArray)
        {
            
            if (byteArray == null || byteArray.Length == 0)
            {
                throw new ArgumentException("The PDF byte array is null or empty.");
            }
            using (var skStream = new SKMemoryStream(byteArray))
            {
                // Use SkiaSharp to decode the PDF content into a SKBitmap
                using (var skBitmap = SKBitmap.Decode(skStream))
                {
                    if (skBitmap != null) // Check if skBitmap is not null
                    {
                        // Now, 'skBitmap' contains the image from the byte array

                        // You can do further processing or display the bitmap as needed
                        // Example: Save the bitmap to a file
                        using (var image = SKImage.FromBitmap(skBitmap))
                        using (var data = image.Encode(SKEncodedImageFormat.Jpeg, 100))
                        using (var stream = new MemoryStream())
                        {
                            data.SaveTo(stream);
                            // Adjust the file name and format accordingly
                            File.WriteAllBytes("output.jpg", stream.ToArray());
                        }
                    }
                    else
                    {
                        // Handle the case where skBitmap is null, e.g., log an error or throw an exception
                        throw new InvalidOperationException("Failed to decode SKBitmap from the PDF byte array.");
                    }
                }
            }
        }

        // private System.Drawing.Bitmap ConvertPdfiumBitmapToSystemBitmap(PdfiumBitmap pdfiumBitmap)
        // {
        //     var systemBitmap = new System.Drawing.Bitmap(pdfiumBitmap.Width, pdfiumBitmap.Height)
        //
        //     return systemBitmap;
        // }
        //
        // private Image ConcatenateImages(List<System.Drawing.Bitmap> images)
        // {
        //
        //     int totalHeight = images.Sum(image => image.Height);
        //     int maxWidth = images.Max(image => image.Width);
        //
        //     var finalImage = new System.Drawing.Bitmap(maxWidth, totalHeight);
        //
        //     using (var g = Graphics.FromImage(finalImage))
        //     {
        //         int yOffset = 0;
        //         foreach (var image in images)
        //         {
        //             g.DrawImage(image, 0, yOffset);
        //             yOffset += image.Height;
        //         }
        //     }
        //
        //     return finalImage;
        // }
    }
    
    

    
}