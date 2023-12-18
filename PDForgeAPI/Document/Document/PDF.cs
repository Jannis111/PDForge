using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Document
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

        public IPDFBuilderBase SetDocumentName(string name)
        {
            name = name.Replace(' ', '_');

            this.name = name;

            return this;
        }

        public IPDFBuilderBase AddPage(Action<IPageBuilder> action)
        {
            nPages++;
            this.document ??= CreateDocument();
            var canvas = document.BeginPage(width, height);
            var pageBuilder = new Page(canvas, margin);
            pageBuilder.pageNumber = nPages;

            if (this.header != null)
            {
                pageBuilder.defaultHeader = this.header;
            }
            if (this.footer != null)
            {
                pageBuilder.defaultFooter = this.footer;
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

            documentCloser.CloseDocument(this.document);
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
                throw new ArgumentException("Margin is too big for this page, change the margin or the dimensions of this page!");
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

            this.stream = new MemoryStream();

            return documentCreator.CreateDocument(stream, metadata);
        }


        public IPDFBuilderBase SetDefaultHeader(Action<IHeaderBuilder> headerAction)
        {
            Header header = new Header();
            headerAction(header);
            if (header.margin > this.height)
            {
                throw new ArgumentException("Footeer margin is too big for this page");

            }
                this.header = headerAction;
                return this;
        }
        
        public IPDFBuilderBase SetDefaultFooter(Action<IFooterBuilder> footerAction)
        {
            Footer footer = new Footer(1);
            footerAction(footer);
            if (footer.upperMargin > this.height)
            {
                throw new ArgumentException("Margin is too big for this page");

            }
                this.footer = footerAction;
                return this;
        }

        public IPDFBuilderBase SetBackgroundImage(string imagePath)
        {
            this.backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadImageFromFilePath(imagePath));

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(Stream imageStream)
        {
            this.backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadFromStream(imageStream));

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(Byte[] imageByteArray)
        {
            this.backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadFromByteArray(imageByteArray));

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(string imagePath, double opacity)
        {
            this.backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadImageFromFilePath(imagePath), opacity);

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(Stream imageStream, double opacity)
        {
            this.backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadFromStream(imageStream), opacity);

            return this;
        }

        public IPDFBuilderBase SetBackgroundImage(byte[] imageByteArray, double opacity)
        {
            this.backgroundBuilder = new Background();
            backgroundBuilder.SetBackgroundImage(ImageLoader.LoadFromByteArray(imageByteArray), opacity);

            return this;
        }

        public IPDFBuilderBase SetBackgroundColor(string hexCodeColor)
        {
            this.backgroundBuilder = new Background();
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
            this.stream.Seek(0, SeekOrigin.Begin);

            // Copy the content of the existing stream to the file stream
            this.stream.CopyTo(fileStream);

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
    }
}