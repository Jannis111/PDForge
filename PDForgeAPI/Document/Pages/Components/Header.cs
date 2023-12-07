using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;
using System.Xml.Linq;


namespace PDForgeAPI.Document.Pages.Components
{
    public class Header : ElementContainer, IHeaderBuilder
    {
        internal float margin = 144f;

        internal ElementContainer element = new ElementContainer();

        public Header()
        {
          
        }

        public IHeaderBuilder AddHeader(Action<IHeaderBuilder> header)
        {
            header(this);
            return this;
        }


        public IHeaderBuilder SetMargins(float margin, Unit unit)
        {

            switch (unit)
            {
                case Unit.CM:
                    this.margin = (float) (margin * 28.3464566929);
                    break;
                case Unit.INCH:
                    this.margin = margin * 72;
                    break;
                
            };

            return this;
        }



        private float DrawElements(SKCanvas canvas, float startYPosition, float width)
        {
            var localCurrentY = startYPosition;
            foreach (var element in elements)
            {
                var container = CalculateSKRect(localCurrentY, width, element);
                element.Draw(canvas, container);
                localCurrentY += element.CalculateHeight(width );
            }
            return localCurrentY ;
        }

        /*
        private SKRect CalculateSKRect(float startY, float startX, float width, Element element)
        {
            var height = element.CalculateHeight(width - columnPadding * 2 - borderLineWidth);

            return new SKRect(startX + columnPadding + borderLineWidth / 2, startY + borderLineWidth / 2 + columnPadding, startX + width - columnPadding - borderLineWidth / 2, startY + height + borderLineWidth / 2);
        }*/

       
    }
}

