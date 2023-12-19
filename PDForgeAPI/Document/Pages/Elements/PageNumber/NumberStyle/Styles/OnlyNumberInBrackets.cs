using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle.Styles;

public class OnlyNumberInBrackets : PageNumberStyle
{
    public PageNumber CreatePageNumberObject(int pageNr, Action<ITextBuilder> textConfiguration)
    {
        var text = CreatePageNumberString(pageNr);
        PageNumber pageNumber = new PageNumber(pageNr);

        pageNumber.AddPageNumberText(text, textConfiguration);

        return pageNumber;
    }

    private string CreatePageNumberString(int pagenr)
    {
        return $"({pagenr})";
    }
}