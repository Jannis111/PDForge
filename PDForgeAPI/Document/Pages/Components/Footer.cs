using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.PageNumber;
using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Components
{
    /// <summary>
    /// Represents a footer component in a document, allowing for customization of margins and addition of page numbering.
    /// </summary>
    public class Footer : IFooterBuilder
    {
        internal int pageNr;
        internal double upperMargin = 0.5 * 72d;


        public Footer(int pageNumber)
        {
            this.pageNr = pageNumber;
        }
        
        /// <summary>
        /// Sets the upper margin of the footer.
        /// </summary>
        /// <example>
        /// <code>
        /// footer.SetMargins(1, Unit.CM);
        /// </code>
        /// </example>
        /// <param name="margin">The size of the margin.</param>
        /// <param name="unit">The unit of measurement for the margin (CM or INCH).</param>
        /// <returns>An instance of <see cref="IFooterBuilder"/> for method chaining.</returns>
        
        public override IFooterBuilder SetMargins(double margin, Unit unit)
        {
            this.upperMargin = CalculateMarginPoints(margin, unit);
            return this;
        }
        
        /// <summary>
        /// Adds page numbering to the footer with a specified style and text styling.
        /// </summary>
        /// <example>
        /// <code>
        /// footer.AddPageNumbering(Style.OnlyNumber, textStyling =>
        /// {
        ///     textStyling.SetFont("Arial").SetTextSize(10).SetTextColor(Colors.Black);
        /// });
        /// </code>
        /// </example>
        /// <param name="style">The style of page numbering.</param>
        /// <param name="textConfiguration">A lambda expression to configure the text properties.</param>
        /// <returns>An instance of <see cref="IFooterBuilder"/> for method chaining.</returns>


        public override IFooterBuilder AddPageNumbering(PageNumberStyle style, Action<ITextBuilder> textConfiguration)
        {
            Element pageNumber = (PageNumber)style.CreatePageNumberObject(pageNr, textConfiguration);
            elements.Add(pageNumber);

            return this;
        }

        public double CalculateMarginPoints(double margin, Unit unit)
        {
            switch (unit)
            {
                case Unit.CM:
                    return margin * 28.3464566929;
                case Unit.INCH:
                    return margin * 72;
                default:
                    break;
            }

            return margin;
        }

        public override float Render(SKCanvas canvas, float currentVerticalPosition, float margin)
        {
            //make sure the footer is drawn at the bottom of the page
            var footerHeight = elements.Sum(e => e.CalculateHeight(canvas.LocalClipBounds.Width - margin * 2));
            var footerVerticalPosition = canvas.LocalClipBounds.Height - footerHeight - margin;

            //check if the footer isn't too large to fit on the page given the desired upper margin
            if (footerVerticalPosition < currentVerticalPosition + upperMargin)
            {
                throw new ArgumentException("The footer is too large to fit on the page with the desired footer upper margin!");
            }

            return base.Render(canvas, footerVerticalPosition, margin);
        }
    }
}
