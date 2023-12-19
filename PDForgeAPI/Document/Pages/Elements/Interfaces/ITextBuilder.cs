using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces
{
    public interface ITextBuilder
    {
        ITextBuilder SetFont(string font);
        ITextBuilder SetTextSize(int size);
        ITextBuilder SetTextColor(string color);
        ITextBuilder SetBold();
        ITextBuilder SetUnderline();
        ITextBuilder SetStrikethrough();
        ITextBuilder SetItalics();
        ITextBuilder SetAlignment(Alignment alignment);
    }
}