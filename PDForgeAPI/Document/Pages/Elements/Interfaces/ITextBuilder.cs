using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces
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
