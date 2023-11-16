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
			this.page = canvas;
		}

	}
}
