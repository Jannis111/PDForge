using PDForge.Document.Page;
using SkiaSharp;

namespace PDForge.Document
{
    public class PDF : IPDFBuilder
    {

        private int nPages = 0;

        private const float cmConvert = 28.3464566929f;

        private const int inchConvert = 72;

        internal float width = (float)8.3 * inchConvert;

        internal float height = (float)11.7 * inchConvert;

        internal string path = AppDomain.CurrentDomain.BaseDirectory;

        internal SKDocument document;
        internal SKRect margin { get; set; } = new SKRect(72, 72, (float)525.6, (float)770.4);


        public PDF()
        {
            document = SKDocument.CreatePdf(Path.Combine(path, "untitled.pdf"));
        }

        public IPDFBuilder SetDocumentName(string name)
        {
            _ = name.Replace(' ', '_');
            SKDocumentPdfMetadata metadata = new()
            {
                Title = name,
                Creation = DateTime.Now
            };

            document.Close();
            document.Dispose();
            File.Delete(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "untitled.pdf"));

            if (System.IO.Path.Exists(Path.Combine(path, name + ".pdf")))
            {
                throw new IOException($"File already exists for filepath: {Path.Combine(path, name + ".pdf")}");
            }

            this.document = SKDocument.CreatePdf(Path.Combine(path, name + ".pdf"), metadata);

            return this;
        }

        public IPDFBuilder SetFilePath(string path)
        {
            this.path = path;
            return this;
        }


        public IPDFBuilder AddPage(Action<IPageBuilder> action)
        {
            var canvas = document.BeginPage(width, height, margin);
            var pageBuilder = new Page.Page(canvas);
            action(pageBuilder);
            pageBuilder.Render();
            document.EndPage();
            nPages++;
            return this;
        }


        public IPDFBuilder SetDimensions(float width, float height, Unit unit)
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

        public void GeneratePDF()
        {
            if (nPages == 0)
            {
                throw new InvalidOperationException("No pages added to document");
            }

            var directory = System.IO.Path.GetDirectoryName(path);
            if (!(System.IO.Directory.Exists(directory)))
            {
                throw new System.IO.DirectoryNotFoundException($"Directory not found:{directory}");
            }
            document.Close();
        }

        public IPDFBuilder SetMargins(float margin, Unit unit)
        {
            var marginInPoints = CalculateMargin(margin, unit);
            if (marginInPoints * 2 <= width && marginInPoints * 2 <= height)
            {
                this.margin = CalculateSKRect(marginInPoints);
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

        private SKRect CalculateSKRect(float marginInPoints)
        {
            var leftX = marginInPoints;
            var leftY = marginInPoints;
            var rightX = width - marginInPoints;
            var rightY = height - marginInPoints;

            return new SKRect(leftX, leftY, rightX, rightY);
        }
    }
}