using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle.Styles;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;

public static class Style
{
    public static PageNumberStyle NumberWrittenOut => new NumberWrittenOut();
    public static PageNumberStyle RomanNumber => new RomanNumber();
    public static PageNumberStyle OnlyNumber => new OnlyNumber();
    public static PageNumberStyle OnlyNumberInBrackets => new OnlyNumberInBrackets();
}