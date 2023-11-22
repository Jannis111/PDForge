using PDForgeAPI.API.Utility;

namespace PDForgeAPI.API.Document.Pages.Elements
{
    public interface ITextBuilder
    {
        ITextBuilder SetFont(string font); // verandert naar string
        ITextBuilder SetTextSize(int size);
        ITextBuilder SetTextColor(string color); // verandert naar string
        ITextBuilder SetBold();
        ITextBuilder SetUnderline();
        ITextBuilder SetStrikethrough();
        ITextBuilder SetItalics();
        ITextBuilder SetAlignment(Alignment alignment);
    }
}
