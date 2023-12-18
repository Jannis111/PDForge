using PDForgeAPI.Document.Pages.Elements.Interfaces;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber;

public interface PageNumberStyle
{

    public IPageNumberStyle CreatePageNumberObject(int pageNr, Action<ITextBuilder> textConfiguration);


    public IPageNumberStyle CreatePageNumberString(int pagenr);
}