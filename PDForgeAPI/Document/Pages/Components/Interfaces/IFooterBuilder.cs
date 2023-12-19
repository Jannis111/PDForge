using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;
using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Components.Interfaces;

public abstract class IFooterBuilder : ElementContainer
{
    public abstract IFooterBuilder SetMargins(double margin, Unit unit);
    public abstract IFooterBuilder AddPageNumbering(PageNumberStyle style, Action<ITextBuilder> textConfiguration);
}