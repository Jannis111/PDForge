namespace PDForge.Document
{
    using global::PDForge.Document.Page;
    using SkiaSharp;
	public class PDF : IPDFBuilder
	{
		private int nPages;

		private int width;

		private int height;

		private string path;

		public SKDocument document { get; set; }

		private IPageBuilder iPageBuilder;

		public SKRect margin { get; set; }

		public PDF()
		{
		}

		public IPDFBuilder SetDocumentName(string name)
		{
			return null;
		}

		public IPDFBuilder SetFilePath(string path)
		{
			return null;
		}

		public IPDFBuilder AddPage(Action<IPageBuilder> action)
		{
			return null;
		}

		public IPDFBuilder SetDimensions(int length, int width, Unit unit)
		{
			return null;
		}

		public IPDFBuilder GeneratePDF()
		{
			return null;
		}

        public IPDFBuilder SetMargins(int margin, Unit unit)
        {
			return null;
        }

		private float CalculateMargin(int margin, Unit unit)
		{
			//calculate margin to points (from SkiaSharp)
			return (float)0;
		}

		private SKRect CalculateSKRect(float margin)
		{
			//Create SKRect object with calculated margins
			return new SKRect(0, 0, 0, 0);
		}
    }
}
