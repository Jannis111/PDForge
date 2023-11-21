using PDForge.API.Document.Page.Components;
using SkiaSharp;

namespace API.Document.Page
{

    public class Page : IPageBuilder
    {
        private int number;

        private SKCanvas page;

        private Background background = new();

        public Page(SKCanvas page)
        {
            page.Clear(background.color);
            this.page = page;
        }

    }
}
