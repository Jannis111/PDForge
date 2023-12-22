using PDForgeAPI.Document.Pages.Components.Interfaces;

namespace PDForgeAPI.Document.Pages
{
    public interface IPageBuilder
    {

        List<ElementContainer> Render();

        IPageBuilder AddBody(Action<ElementContainer> configureBody);

        IPageBuilder AddHeader(Action<IHeaderBuilder> headerActions);

        IPageBuilder AddFooter(Action<IFooterBuilder> footerActions);

    }
}

