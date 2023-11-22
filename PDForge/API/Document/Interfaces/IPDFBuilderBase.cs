using PDForgeAPI.API.Document.Pages;

namespace PDForgeAPI.API.Document.Interfaces
{
    public interface IPDFBuilderBase
    {

        IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        void GeneratePDF();

        IPDFBuilderBase SetMargins(float margin, Unit unit);
    }
}
