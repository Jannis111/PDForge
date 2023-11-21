using PDForgeAPI.API.Document.Page;

namespace PDForgeAPI.API.Document.Interfaces
{
    public interface IPDFBuilderReduced : IPDFBuilderBase
    {
        IPDFBuilderBase SetDocumentName(string name);

        IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        void GeneratePDF();

        IPDFBuilderBase SetMargins(float margin, Unit unit);
    }
}
