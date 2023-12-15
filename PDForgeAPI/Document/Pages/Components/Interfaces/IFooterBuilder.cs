namespace PDForgeAPI.Document.Pages.Components.Interfaces;

public interface IFooterBuilder : ElementContainer
{
    IFooterBuilder SetMargins(double margin, Unit unit);
    
    IFooterBuilder AddPageNumbering(style PageNumberStyle, String text);
    
}

