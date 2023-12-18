using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.PageNumber;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Components
{
    public class Footer : IFooterBuilder
    {
        internal int pageNr;
        internal double upperMargin;


        public Footer(int pageNumber)
        {
            this.pageNr = pageNumber;
        }


        public override IFooterBuilder SetMargins(double margin, Unit unit)
        {
            CalculateMarginPoints(margin, unit);
            this.upperMargin = margin;
            return this;
        }

        public override IFooterBuilder AddPageNumbering(PageNumberStyle style, Action<ITextBuilder> textConfiguration)
        {
            Element pageNumber = style.CreatePageNumberObject(pageNr, textConfiguration);
            elements.Add(pageNumber);

            return this;
        }

        public double CalculateMarginPoints(double margin, Unit unit)
        {
            switch (unit)
            {
                case Unit.CM:
                    return margin * 28.3464566929;
                    break;
                case Unit.INCH:
                    return margin * 72;
                    break;
                default:
                    break;
            }

            return margin;
        }
        
        public override float Render(SKCanvas canvas, float currentVerticalPosition, float margin)
        {
            currentVerticalPosition += (float)this.upperMargin;
            currentVerticalPosition = base.Render(canvas, currentVerticalPosition, margin);
            return currentVerticalPosition += (float )this.upperMargin;
        }
    }
}
