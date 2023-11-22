using PDForgeAPI.API.Document.Pages.Elements;

namespace PDForgeAPI.API.Document.Pages
{
    public interface IPageBuilder
    {

        IPageBuilder AddText(string text, Action<ITextBuilder> configureText);

    }
}

