using PDForgeAPI.API.Document.Page.Components;
using SkiaSharp;

namespace PDForgeAPI.API.Document.Page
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
