using PDForgeAPI.Document.Pages.Elements.Interfaces;

namespace PDForgeAPI.Document.Pages.Components.Interfaces;

public interface IFooterBuilder : ElementContainer
{
    IFooterBuilder SetMargins(double margin, Unit unit);
    
    IFooterBuilder AddPageNumbering(style PageNumberStyle,  Action<ITextBuilder> textConfiguration);
    
}

