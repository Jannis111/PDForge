using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Components
{
    public class Header : IHeaderBuilder
    {
        internal float margin = 36f;

        public Header()
        {

        }

        public override IHeaderBuilder SetMargins(float margin, Unit unit)
        {

            switch (unit)
            {
                case Unit.CM:
                    this.margin = (float)(margin * 28.3464566929);
                    break;
                case Unit.INCH:
                    this.margin = margin * 72;
                    break;

            };

            return this;
        }
    }
}

