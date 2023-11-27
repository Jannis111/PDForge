using PDForgeAPI.Document.Pages;
using SkiaSharp;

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

    }
}

