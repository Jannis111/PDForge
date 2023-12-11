using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components.Interfaces;

namespace PDForgeAPI.Document.Interfaces
{

    public interface IPDFBuilder : IPDFBuilderBase
    {
        new IPDFBuilderBase SetDocumentName(string name);

        new IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        new IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        new IPDFBuilderBase SetMargins(float margin, Unit unit);

        new IPDFBuilderBase SetDefaultHeader(Action<IHeaderBuilder> headerAction);

        new IPDFBuilderBase SetBackgroundImage(string imagePath);

        new IPDFBuilderBase SetBackgroundImage(Stream imageStream);

        new IPDFBuilderBase SetBackgroundImage(Byte[] imageByteArray);

        new IPDFBuilderBase SetBackgroundColor(string hexCodeColor);
    }
}

