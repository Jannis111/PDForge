using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Document.Pages.Elements;

namespace PDForgeAPI.Document.Pages.Components
{
    public class Footer : IFooterBuilder
    {
        internal int pageNumber;
        internal double margin;
        public Footer()
        {

        }


        public IFooterBuilder SetMargins(double margin, Unit unit)
        {
            CalculateMarginPoints(margin, unit);
            return this;
        }

        public IFooterBuilder AddPageNumbering(style PageNumberStyle, string text)
        {
            return this;
        }
        
        public void CalculateMarginPoints(double margin, Unit unit)
        {
            switch (unit)
            {
                case Unit.CM:
                    this.margin = margin * 28.3464566929;
                    break;
                case Unit.INCH:
                    this.margin = margin * 72;
                    break;
                default:
                    break;
            }
            
        }
    }
}
