namespace PDForgeAPI.Document.Pages.Elements.Interfaces;

public interface IPageNumberBuilder
{
    IPageNumberBuilder AddPageNumberText(String text, Action<ITextBuilder> textConfiguration);
}