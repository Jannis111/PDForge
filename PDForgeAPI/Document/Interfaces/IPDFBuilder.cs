using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components.Interfaces;

namespace PDForgeAPI.Document.Interfaces
{

    public interface IPDFBuilder : IPDFBuilderReduced
    {
        new IPDFBuilderBase SetDocumentName(string name);

        IPDFBuilderBase SaveToStream(Stream stream);

        IPDFBuilderReduced SaveToFilePath(string path);

        new IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        new IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        new void GeneratePDF();

        new IPDFBuilderBase SetMargins(float margin, Unit unit);

        new IPDFBuilderBase SetDefaultHeader(Action<IHeaderBuilder> headerAction);

        new IPDFBuilderBase SetBackgroundImage(string imagePath);

        new IPDFBuilderBase SetBackgroundImage(Stream imageStream);

        new IPDFBuilderBase SetBackgroundImage(Byte[] imageByteArray);

        new IPDFBuilderBase SetBackgroundImage(string imagePath, double opacity);

        new IPDFBuilderBase SetBackgroundImage(Stream imageStream, double opacity);

        new IPDFBuilderBase SetBackgroundImage(Byte[] imageByteArray, double opacity);

        new IPDFBuilderBase SetBackgroundColor(string hexCodeColor);
    }
}

