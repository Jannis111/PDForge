using PDForgeAPI.Document.Interfaces;

namespace PDForgeAPI.Document.Pages
{
    public interface IPageBuilder
    {

        //IPageBuilder AddText(string text, Action<ITextBuilder> configureText); verhuist naar ElementContainer
       //IPageBuilder AddHeader(Action<ElementContainer> configureHeader);

        IPageBuilder AddBody(Action<ElementContainer> configureBody);

        IPageBuilder AddFooter(Action<ElementContainer> configureFooter);

        IPageBuilder AddHeader(Action<IHeaderBuilder> headerActions);

    }
}

