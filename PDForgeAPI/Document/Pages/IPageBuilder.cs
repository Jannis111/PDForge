using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages.Elements;

namespace PDForgeAPI.Document.Pages
{
    public interface IPageBuilder
    {

        //IPageBuilder AddText(string text, Action<ITextBuilder> configureText); verhuist naar ElementContainer
        IPageBuilder AddHeader(Action<ElementContainer> configureHeader);

    }
}

