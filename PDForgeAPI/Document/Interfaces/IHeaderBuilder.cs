namespace PDForgeAPI.Document.Interfaces;

public interface IHeaderBuilder
{
    IHeaderBuilder AddText(string text, Action<ITextBuilder> action);
    IHeaderBuilder SetMargin(int margin);
    
}