using PDForgeAPI.Document.Interfaces;

namespace PDForgeAPI.Document.Pages
{
    public interface IPageBuilder
    {

        IPageBuilder AddBody(Action<ElementContainer> configureBody);

        IPageBuilder AddFooter(Action<ElementContainer> configureFooter);

        IPageBuilder AddHeader(Action<IHeaderBuilder> headerActions);

    }
}

