using PDForge.Document.Page;

namespace PDForge.Document
{

    public interface IPDFBuilder
    {
        IPDFBuilder SetDocumentName(string name);

        IPDFBuilder SetFilePath(string path);

        IPDFBuilder AddPage(Action<IPageBuilder> action);

        IPDFBuilder SetDimensions(float width, float height, Unit unit);

        void GeneratePDF();

        IPDFBuilder SetMargins(float margin, Unit unit);

    }
}
