namespace PDForgeAPI.Document.Pages
{
    public interface IPageBuilder
    {
        /// <summary>
        /// Adds and configures the body content of a page.
        /// </summary>
        /// <param name="configureBody">An action that configures the body content using the methods defined in <see cref="ElementContainer"/> such as
        /// <c>AddText</c> and <c> AddImage</c> etc.</param>
        /// <returns>An instance of <see cref="IPageBuilder"/> for method chaining.</returns>
        /// <c>AddText</c> and <c> AddImage</c> etc.</param>
        /// <returns>An instance of <see cref="IPageBuilder"/> for method chaining.</returns>
        IPageBuilder AddBody(Action<ElementContainer> configureBody);

        IPageBuilder AddHeader(Action<IHeaderBuilder> headerActions);

        IPageBuilder AddFooter(Action<IFooterBuilder> footerActions);

    }
}

