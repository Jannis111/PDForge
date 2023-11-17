namespace PDForge.Document.Page
{
    using global::PDForge.Document.Components;
    using PDForge.Document.Components;
    using SkiaSharp;

	public class Page : IPageBuilder
	{
		private int number;

		private SKCanvas page;

		private Background background = new Background();

		public Page(SKCanvas page)
		{
			page.Clear(background.color);
			this.page = page;
		}

	}
}
