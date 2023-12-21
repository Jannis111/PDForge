using PDForgeAPI.Document.Pages.Elements.Interfaces;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;

public interface PageNumberStyle
{

    public IPageNumberBuilder CreatePageNumberObject(int pageNr, Action<ITextBuilder> textConfiguration);

}