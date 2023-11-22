using PDForge.Document.Components;
using PDForge.Elements;
using SkiaSharp;

namespace PDForge.Document.Page
{

    public class Page : IPageBuilder
    {
        private List<Element> elements = new List<Element>();

        private SKCanvas canvas;

        private Background background = new();

        private float currentVerticalPosition = 0;

        public Page(SKCanvas page)
        {
            page.Clear(background.color);
            this.canvas = page;
        }

        public void Render()
        {
            foreach (var element in elements)
            {
                element.Draw(canvas);
            }
        }

        public IPageBuilder AddText(string text, Action<ITextBuilder> action)
        {
            var newText = new Text(text, this.currentVerticalPosition);
            action(newText);
            currentVerticalPosition += newText.lastYPosition;
            elements.Add(newText);
            return this;
        }

    }
}

