using PDForgeAPI.Document.Pages.Components.Interfaces;

namespace PDForgeAPI.Document.Pages
{
    public interface IPageBuilder
    {

        IPageBuilder AddBody(Action<ElementContainer> configureBody);

        IPageBuilder AddFooter(Action<ElementContainer> configureFooter);

        IPageBuilder AddHeader(Action<IHeaderBuilder> headerActions);

        IPageBuilder AddFooter(Action<IFooterBuilder> footerActions);

    }
}

