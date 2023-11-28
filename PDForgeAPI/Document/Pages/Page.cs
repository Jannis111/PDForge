using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages
{

    public class Page : IPageBuilder
    {

        private SKCanvas canvas;

        private Background background = new();

        internal float currentVerticalPosition = 0;
        private List<Element> elements = new List<Element>();

        public Page(SKCanvas page)
        {
            page.Clear(background.color);
            canvas = page;
        }

        public IPageBuilder AddText(string text, Action<ITextBuilder> action)
        {
            var newText = new Text(text, currentVerticalPosition);
            action(newText);
            elements.Add(newText);
            currentVerticalPosition = newText.lastYPosition;
            return this;
        }
        public void Render()
        {
            canvas.Clear(background.color);

            foreach (var element in elements)
            {
                element.Draw(canvas, currentVerticalPosition);
                currentVerticalPosition = element is Text textElement ? textElement.lastYPosition : currentVerticalPosition;
            }
        }

    }
}

