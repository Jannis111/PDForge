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

		private SKDocument document;

		private IPageBuilder iPageBuilder;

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

	}
}
