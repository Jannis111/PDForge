using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Document.Interfaces
{

    public interface IPDFBuilder : IPDFBuilderBase
    {
        /// <summary>
        /// Sets the name of the PDF document.
        /// </summary>
        /// <param name="name">The name to be assigned to the document.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetDocumentName(string name);

        new IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        new IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        new IPDFBuilderBase SetMargins(float margin, Unit unit);

        new IPDFBuilderBase SetDefaultHeader(Action<IHeaderBuilder> headerAction);

        new IPDFBuilderBase SetDefaultFooter(Action<IFooterBuilder> footerAction);

        new IPDFBuilderBase SetBackgroundImage(string imagePath);

        new IPDFBuilderBase SetBackgroundImage(Stream imageStream);

        new IPDFBuilderBase SetBackgroundImage(byte[] imageByteArray);

        new IPDFBuilderBase SetBackgroundImage(string imagePath, double opacity);

        new IPDFBuilderBase SetBackgroundImage(Stream imageStream, double opacity);

        new IPDFBuilderBase SetBackgroundImage(byte[] imageByteArray, double opacity);

        new IPDFBuilderBase SetBackgroundColor(string hexCodeColor);
    }
}

