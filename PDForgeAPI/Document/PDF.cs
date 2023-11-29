namespace PDForgeAPI.Document
{
    public class PDF : IPDFBuilder
    {

        private int nPages = 0;

        private const float cmConvert = 28.3464566929f;

        private const int inchConvert = 72;

        internal float width = (float)8.3 * inchConvert;

        internal float height = (float)11.7 * inchConvert;

        internal string path = AppDomain.CurrentDomain.BaseDirectory;

        internal string name = "untitled";

        internal SKDocument document;
        internal SKRect margin { get; set; } = new SKRect(72, 72, (float)525.6, (float)770.4);

        internal float margin = 72;

        internal Stream? stream;

        public IPDFBuilderBase SetDocumentName(string name)
        {
            name = name.Replace(' ', '_');

            if (Path.Exists(Path.Combine(path, name + ".pdf")))
            {
                throw new IOException($"File already exists for filepath: {Path.Combine(path, name + ".pdf")}");
            }

            this.name = name;

            return this;
        }

        public IPDFBuilderReduced SaveToFilePath(string path)
        {
            if (!Directory.Exists(path))
            {
                throw new DirectoryNotFoundException($"Directory not found:{path}");
            }
            this.path = path;
            return this;
        }

        public IPDFBuilderBase SaveToStream(Stream stream)
        {
            this.stream = stream;
            return this;
        }


        public IPDFBuilderBase AddPage(Action<IPageBuilder> action)
        {
            if (this.document == null)
            {
                this.document = CreateDocument();
            }
            SKRect rectMargin = CalculateSKRect(this.margin);
            var canvas = document.BeginPage(width, height, rectMargin);
            var pageBuilder = new Page(canvas);
            var canvas = document.BeginPage(width, height);
            var pageBuilder = new Page(canvas, margin);
            action(pageBuilder);
            pageBuilder.Render();
            document.EndPage();
            nPages++;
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

        public void GeneratePDF()
        {
            if (nPages == 0)
            {
                throw new InvalidOperationException("No pages added to document");
            }
            document.Close();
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

        private SKRect CalculateSKRect(float marginInPoints)
        {
            if (marginInPoints * 2 <= width && marginInPoints * 2 <= height)
            {
                var leftX = marginInPoints;
                var leftY = marginInPoints;
                var rightX = width - marginInPoints;
                var rightY = height - marginInPoints;

                return new SKRect(leftX, leftY, rightX, rightY);
            }
            else
            {
                throw new ArgumentException("Margin is too big for this page, change the margin or the dimensions of this page!");
            }
        }

        private SKDocument CreateDocument()
        {
            SKDocumentPdfMetadata metadata = new()
            {
                Title = name,
                Creation = DateTime.Now
            };

            if (this.stream != null)
            {
                return SKDocument.CreatePdf(this.stream, metadata);
            }
            else
            {
                return SKDocument.CreatePdf(Path.Combine(path, this.name + ".pdf"), metadata);
            }
        }
    }
}