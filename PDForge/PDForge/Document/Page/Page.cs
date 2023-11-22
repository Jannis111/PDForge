using System;
using PDForge.Document.Components;
using PDForge.Document.Page;
using PDForge.Elements;
using SkiaSharp;

namespace PDForge.Document.Page
{

    public class Page : IPageBuilder
    {
        private List<Element> elements = new List<Element>();
        private SKCanvas canvas;
        private SKDocument document;
        private float width;
        private float height;
        private SKRect margin;

        public Page(SKDocument document, float width, float height, SKRect margin)
        {
            this.document = document;
            this.width = width;
            this.height = height;
            this.margin = margin;
            this.canvas = document.BeginPage(width, height, margin);
        }

        public void FinalizePage()
        {
            Render();
            document.EndPage();
            canvas.Dispose();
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
            var newText = new Text(text, new SKPoint(200,200));
            action(newText);

            elements.Add(newText);
            return this;
        }
        
    }
}

