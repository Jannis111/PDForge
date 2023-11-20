namespace PDForge.Elements
{
    using SkiaSharp;

    public interface ITextBuilder
    {
        ITextBuilder SetFont(string font); // verandert naar string
        ITextBuilder SetTextSize(int size);
        ITextBuilder SetTextColor(SKColor color);
        ITextBuilder SetBold();
        ITextBuilder SetUnderline();
        ITextBuilder SetStrikethrough();
        ITextBuilder SetItalics();
        ITextBuilder SetAlignment(SKTextAlign alignment);
    }
}
