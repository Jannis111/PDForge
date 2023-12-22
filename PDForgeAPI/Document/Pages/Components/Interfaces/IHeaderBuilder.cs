using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Components.Interfaces;

public abstract class IHeaderBuilder : ElementContainer
{
    /// <summary>
    /// Sets the margins for the header, with the margin value being converted based on the specified unit.
    /// </summary>
    /// <param name="margin">The margin size to set for the header.</param>
    /// <param name="unit">The unit of measurement for the margin (CM or INCH).</param>
    /// <returns>An instance of <see cref="IHeaderBuilder"/> for method chaining.</returns>

    public abstract IHeaderBuilder SetMargins(float margin, Unit unit);

}