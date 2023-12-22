using PDForgeAPI.Document.Pages.Components.Interfaces;

namespace PDForgeAPI.Document.Pages
{
    /// <summary>
    /// Provides a builder interface for configuring individual pages within a PDF document.
    /// Allows the addition and configuration of body content, headers, and footers.
    /// </summary>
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

        /// <summary>
        /// Adds and configures a header for the page.
        /// </summary>
        /// <param name="headerActions">An action that configures the header using the <see cref="IHeaderBuilder"/> interface.</param>
        /// <returns>An instance of <see cref="IPageBuilder"/> for method chaining.</returns>
        IPageBuilder AddHeader(Action<IHeaderBuilder> headerActions);

        /// <summary>
        /// Adds and configures a footer for the page.
        /// </summary>
        /// <param name="footerActions">An action that configures the footer using the <see cref="IFooterBuilder"/> interface.</param>
        /// <returns>An instance of <see cref="IPageBuilder"/> for method chaining.</returns>
        IPageBuilder AddFooter(Action<IFooterBuilder> footerActions);
    }
}