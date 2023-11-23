using PDForgeAPI.Document.Pages.Elements;

namespace PDForgeAPI.Document.Pages
{
    public interface IPageBuilder
    {

        IPageBuilder AddText(string text, Action<ITextBuilder> configureText);

    }
}

