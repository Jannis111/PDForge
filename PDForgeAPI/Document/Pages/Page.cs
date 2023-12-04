using PDForgeAPI.Document.Interfaces;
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
        internal float margin;

        public List<ElementContainer> containers = new List<ElementContainer>();


        public Page(SKCanvas page, float margin)
        {
            this.margin = margin;
            this.currentVerticalPosition = margin;
            page.Clear(background.color);
            if (background.image != null)
            {
                page.DrawImage(background.image, new SKRect(0, 0, page.LocalClipBounds.Width, page.LocalClipBounds.Height));
            }

            canvas = page;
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
        
        public static void SetDefaultHeader(Action<ElementContainer> headerAction)
        {
            defaultHeaderConfig = headerAction;
        }

        public IPageBuilder AddHeader(Action<ElementContainer> configureHeader)
        {
            Header header = new Header();
            header.AddHeader();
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
    
    public void AddGHeader(Action<Header> HeaderAction)
    {
        var header = new Header();
        headerAction(header);
        containers.Add(header);
    }

}

