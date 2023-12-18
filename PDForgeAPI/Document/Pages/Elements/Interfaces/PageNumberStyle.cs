using PDForgeAPI.Document.Pages.Elements.Interfaces;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber;

public interface PageNumberStyle
{

    public PageNumber CreatePageNumberObject(int pageNr, Action<ITextBuilder> textConfiguration);


    public String CreatePageNumberString(int pagenr);
}