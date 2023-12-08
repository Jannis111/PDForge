using PDForgeAPI.Document.Pages;

namespace PDForgeAPI.Document.Interfaces
{
    public interface IPDFBuilderReduced : IPDFBuilderBase
    {
        IPDFBuilderBase SetDocumentName(string name);
        new IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        new IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        new void GeneratePDF();

        new IPDFBuilderBase SetMargins(float margin, Unit unit);

        new IPDFBuilderBase SetBackgroundImage(string imagePath);

        new IPDFBuilderBase SetBackgroundImage(Stream imageStream);

        new IPDFBuilderBase SetBackgroundImage(Byte[] imageByteArray);

        new IPDFBuilderBase SetBackgroundColor(string hexCodeColor);
    }
}
