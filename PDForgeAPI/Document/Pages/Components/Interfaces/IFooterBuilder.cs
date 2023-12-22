using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;
using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Components.Interfaces;

public abstract class IFooterBuilder : ElementContainer
{
    
    /// <summary>
    /// Sets the upper margin of the footer, converting the margin value based on the specified unit.
    /// </summary>
    /// <param name="margin">The margin size.</param>
    /// <param name="unit">The unit of measurement for the margin (CM or INCH).</param>
    /// <returns>An instance of <see cref="IFooterBuilder"/> for method chaining.</returns>
    public abstract IFooterBuilder SetMargins(double margin, Unit unit);
    
    /// <summary>
    /// Adds page numbering to the footer, configured according to the specified style and text configuration.
    /// </summary>
    /// <param name="style">The style of the page numbering.</param>
    /// <param name="textConfiguration">A configuration action for the page number text.</param>
    /// <returns>An instance of <see cref="IFooterBuilder"/> for method chaining.</returns>
    public abstract IFooterBuilder AddPageNumbering(PageNumberStyle style, Action<ITextBuilder> textConfiguration);
}