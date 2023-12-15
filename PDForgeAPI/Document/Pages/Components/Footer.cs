using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Document.Pages.Elements;

namespace PDForgeAPI.Document.Pages.Components
{
    public class Footer : IFooterBuilder
    {
        internal int pageNumber;

        public Footer()
        {

        }


        public IFooterBuilder SetMargins(double margin, Unit unit)
        {
            throw new NotImplementedException();
        }

        public IFooterBuilder AddPageNumbering(style PageNumberStyle, string text)
        {
            throw new NotImplementedException();
        }
    }
}
