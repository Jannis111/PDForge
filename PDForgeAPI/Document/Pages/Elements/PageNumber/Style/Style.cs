using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.PageNumber.Styles;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber;

public static class Style 
{
    public static PageNumberStyle NumberWrittenOut => new NumberWrittenOut();
    public static PageNumberStyle RomanNumber => new RomanNumber();
    public static PageNumberStyle OnlyNumber => new OnlyNumber();
    public static PageNumberStyle OnlyNumberInBrackets => new OnlyNumberInBrackets();
}