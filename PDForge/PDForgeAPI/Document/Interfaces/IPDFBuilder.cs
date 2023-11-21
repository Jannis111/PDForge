using PDForgeAPI.API.Document.Page;

namespace PDForgeAPI.API.Document.Interfaces
{

    public interface IPDFBuilder : IPDFBuilderReduced, IPDFBuilderBase
    {
        IPDFBuilderBase SetDocumentName(string name);

        IPDFBuilderReduced SetFilePath(string path);

        IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        void GeneratePDF();

        IPDFBuilderBase SetMargins(float margin, Unit unit);

    }
}

