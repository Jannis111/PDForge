using PDForgeAPI.API.Document.Pages.Components;
using PDForgeAPI.API.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.API.Document.Pages
{

    public class Page : IPageBuilder
    {
        private List<Element> elements = new List<Element>();

        private SKCanvas canvas;

        private Background background = new();

        internal float currentVerticalPosition = 0;

        public Page(SKCanvas page)
        {
            page.Clear(background.color);
            canvas = page;
        }

        public IPageBuilder AddText(string text, Action<ITextBuilder> action)
        {
            var newText = new Text(text, currentVerticalPosition);
            action(newText);
            newText.Draw(canvas);
            currentVerticalPosition = newText.lastYPosition;
            return this;
        }

    }
}

