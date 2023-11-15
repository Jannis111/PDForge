namespace PDForge.Document.Page
{
	using SkiaSharp;

	public class Page : IPageBuilder
	{
		private int number;

		private int margin;

		private SKCanvas page;

		public Page(SKCanvas canvas)
		{

		}

		public IPageBuilder SetMargins(int margin, Unit unit)
		{
			return null;
		}

		public IPageBuilder CalculateMargin(int margin, Unit unit)
		{
			return null;
		}

	}
}
