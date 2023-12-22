using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Components
{
    /// <summary>
    /// Represents a header component in a document and provides a method to set margins.
    /// </summary>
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

        public override float Render(SKCanvas canvas, float currentVerticalPosition, float margin)
        {
            currentVerticalPosition = base.Render(canvas, currentVerticalPosition, margin);
            return currentVerticalPosition += this.margin;
        }
    }
}

