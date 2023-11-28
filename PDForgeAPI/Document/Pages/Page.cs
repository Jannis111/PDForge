using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages
{

    public class Page : IPageBuilder
    {

        private SKCanvas canvas;

        private Background background = new();

        internal float currentVerticalPosition = 72;
        private List<Element> elements = new List<Element>();
        internal float margin;

        public Page(SKCanvas page, float margin)
        {
            this.margin = margin;
            this.currentVerticalPosition = margin;
            if (background.image != null)
            {
                page.DrawImage(background.image, new SKRect(0, 0, page.LocalClipBounds.Width, page.LocalClipBounds.Height));
            }
            else
            {
                page.Clear(background.color);
            }

            canvas = page;
        }

        public IPageBuilder AddText(string text, Action<ITextBuilder> action)
        {
            var newText = new Text(text, margin, currentVerticalPosition);
            action(newText);
            elements.Add(newText);
            return this;
        }
        public void Render()
        {
            foreach (var element in elements)
            {
                element.Draw(canvas, currentVerticalPosition);
                currentVerticalPosition = element is Text textElement ? textElement.lastYPosition : currentVerticalPosition;
            }
        }

    }
}

