using PDForgeAPI.Document.Pages.Elements.Interfaces;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber;

public interface IPageNumberStyle
{
    internal String text;
    
    
    public IPageNumberStyle CreatePageNumberObject(int pageNr, Action<ITextBuilder> textConfiguration)
    {
        return this;
    }
    
    public IPageNumberStyle CreatePageNumberString(int pagenr)
    {
        return this;
    }
}