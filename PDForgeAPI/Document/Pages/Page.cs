using Microsoft.VisualBasic;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages.Components;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages
{

    public class Page : IPageBuilder
    {
        internal SKCanvas canvas;
        internal Action<IHeaderBuilder> defaultHeader;
        private Background background = new();
        internal float currentVerticalPosition;
        internal float margin;
        internal List<ElementContainer> containers = new();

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
            CheckDefaultHeader();
            ReorganizeContainerOrder();

            foreach (var container in containers)
            {

                foreach (var element in container.elements)
                {
                    element.Draw(canvas, currentVerticalPosition, margin);
                    currentVerticalPosition = element.GetLastY();
                }

                if (container.GetType() == typeof(Header))
                {
                    currentVerticalPosition += ((Header)container).margin;
                }
            }
        }

        private void ReorganizeContainerOrder()
        {
            Header? containerHeader = null;
            Footer? containerFooter = null;

            foreach (var container in containers.ToList())
            {
                if (container.GetType() == typeof(Header))
                {
                    if (containerHeader == null)
                    {
                        containerHeader = (Header)container;
                        containers.Remove(container);
                        containers.Insert(0, containerHeader);
                    }
                    else
                    {
                        throw new ArgumentException("There can only be one header per page!");
                    }
                }

                if (container.GetType() == typeof(Footer))
                {
                    if (containerFooter == null)
                    {
                        containerFooter = (Footer)container;
                        containers.Remove(container);
                        containers.Insert(containers.Count - 1, containerFooter);
                    }
                    else
                    {
                        throw new ArgumentException("There can only be one footer per page!");
                    }
                }
            }
        }

        private void CheckDefaultHeader()
        {
            if (!(containers.Exists(obj => obj.GetType() == typeof(Header))) && this.defaultHeader != null)
            {
                var header = new Header();
                this.defaultHeader(header);
                containers.Add(header);
            }
        }

        public IPageBuilder AddHeader(Action<IHeaderBuilder> headerActions)
        {

            Header header = new();
            headerActions(header);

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

