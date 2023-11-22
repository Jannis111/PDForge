using PDForgeAPI.API.Document.Pages;

namespace PDForgeAPI.API.Document.Interfaces
{
    public interface IPDFBuilderReduced : IPDFBuilderBase
    {
        IPDFBuilderBase SetDocumentName(string name);
        new IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        new IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        new void GeneratePDF();

        new IPDFBuilderBase SetMargins(float margin, Unit unit);
    }
}
