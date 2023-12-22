using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using SkiaSharp;
using System.ComponentModel;

namespace PDForgeAPI.Document.Pages
{

    public class Page : IPageBuilder
    {
        internal SKCanvas canvas;
        internal Action<IHeaderBuilder>? defaultHeader;
        internal Action<IFooterBuilder>? defaultFooter;
        internal float currentVerticalPosition;
        internal float margin;
        internal List<ElementContainer> containers = new();
        internal int pageNumber;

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

        // Return List of ElementContainer with overflowing elements if overflow occured
        // Else return null
        public List<ElementContainer> Render()
        {
            CheckDefaultHeader();
            CheckDefaultFooter();
            ReorganizeContainerOrder();

            foreach (var container in containers)
            {
                currentVerticalPosition = container.Render(canvas, currentVerticalPosition, margin);

                // check if container has overflowed
                if (container.overFlowElements.Count > 0)
                {
                    return CreateOverflowContainers(container);
                }
            }

            // return empty list if no overflow was found
            return new List<ElementContainer>();
        }

        private List<ElementContainer> CreateOverflowContainers(ElementContainer overflowedContainer)
        {
            List<ElementContainer> overflowContainers = new();

            // Create new body container with overflowed elements
            ElementContainer overflowBody = new()
            {
                elements = overflowedContainer.overFlowElements
            };
            overflowContainers.Add(overflowBody);

            // Add remaing containers to the overflow list
            containers.Skip(containers.IndexOf(overflowedContainer) + 1).ToList().ForEach(overflowContainers.Add);

            return overflowContainers;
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
                        containers.Insert(containers.Count, containerFooter);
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

        private void CheckDefaultFooter()
        {
            if (!(containers.Exists(obj => obj.GetType() == typeof(Footer))) && this.defaultFooter != null)
            {
                var footer = new Footer(pageNumber);
                this.defaultFooter(footer);
                containers.Add(footer);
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

        public IPageBuilder AddFooter(Action<IFooterBuilder> footerActions)
        {
            Footer footer = new Footer(pageNumber);
            footerActions(footer);
            containers.Add(footer);
            return this;
        }
    }

}

