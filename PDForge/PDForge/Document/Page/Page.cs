namespace PDForge.Document.Page
{
	using SkiaSharp;

	public class Page : IPageBuilder
	{
		private int number;

		private SKCanvas page;

		public Page(SKCanvas page)
		{
			this.page = page;
		}

	}
}
