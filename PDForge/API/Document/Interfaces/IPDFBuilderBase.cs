using API.Document;
using API.Document.Page;

namespace PDForge.API.Document.Interfaces
{
    public interface IPDFBuilderBase
    {

        IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        void GeneratePDF();

        IPDFBuilderBase SetMargins(float margin, Unit unit);
    }
}
