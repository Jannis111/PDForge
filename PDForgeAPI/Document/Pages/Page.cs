using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages
{

    internal class Page : IPageBuilder
    {

        private SKCanvas canvas;

        private Background background = new();

        internal float currentVerticalPosition = 0;

        public Page(SKCanvas page)
        {
            page.Clear(background.color);
            canvas = page;
        }

        public IPageBuilder AddText(string text, Action<ITextBuilder> configureText)
        {
            var newText = new Text(text, currentVerticalPosition);
            configureText(newText);
            newText.Draw(canvas);
            currentVerticalPosition = newText.lastYPosition;
            return this;
        }

    }
}

