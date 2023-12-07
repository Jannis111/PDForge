using Microsoft.VisualBasic;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages
{

    public class Page : IPageBuilder
    {


        private SKCanvas canvas;


        internal float currentVerticalPosition = 72;
        internal float margin;

        public List<ElementContainer> containers = new List<ElementContainer>();


        public Page(SKCanvas page, float margin)
        {
            this.margin = margin;
            this.currentVerticalPosition = margin;
            

            canvas = page;
        }


        
        internal void SetBackground(Background background)
        {
            canvas.Clear(background.color);
            if (background.image != null)
            {
                canvas.DrawImage(background.image, new SKRect(0, 0, canvas.LocalClipBounds.Width, canvas.LocalClipBounds.Height));
            }

        }


        public void Render()
        {
            if (!(containers.Any(obj => obj.GetType() == typeof(Header))))
            {
                var header = new Header();
                //headerAction(header);
                containers.Add(header);
            }

            foreach (var container in containers)
            {

                foreach (var element in container.Elements)
                {
                    element.Draw(canvas, currentVerticalPosition, margin);
                    currentVerticalPosition = element is Text textElement ? textElement.lastYPosition : currentVerticalPosition;
                }
            }
        }

        public IPageBuilder AddHeader(Action<ElementContainer> configureHeader)
        {
            ElementContainer header = new Header();
            configureHeader(header);
            containers.Add(header);
            return this;
        }

        public IPageBuilder AddBody(Action<ElementContainer> configureBody)
        {
            ElementContainer body = new Body();
            configureBody(body);
            containers.Add(body);
            return this;
        }

        public IPageBuilder AddFooter(Action<ElementContainer> configureFooter)
        {
            ElementContainer footer = new Footer();
            configureFooter(footer);
            containers.Add(footer);
            return this;
        }

      



    }
}

