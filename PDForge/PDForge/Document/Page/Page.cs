using PDForge.Document.Components;
using SkiaSharp;

namespace PDForge.Document.Page
{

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
