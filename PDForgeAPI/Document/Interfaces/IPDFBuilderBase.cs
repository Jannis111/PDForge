using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components.Interfaces;

namespace PDForgeAPI.Document.Interfaces
{
    public interface IPDFBuilderBase
    {

        IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        void GeneratePDF();

        IPDFBuilderBase SetMargins(float margin, Unit unit);

        IPDFBuilderBase SetDefaultHeader(Action<IHeaderBuilder> headerAction);
        IPDFBuilderBase SetBackgroundImage(string imagePath);

        IPDFBuilderBase SetBackgroundImage(Stream imageStream);

        IPDFBuilderBase SetBackgroundImage(Byte[] imageByteArray);

        IPDFBuilderBase SetBackgroundImage(string imagePath, double opacity);

        IPDFBuilderBase SetBackgroundImage(Stream imageStream, double opacity);

        IPDFBuilderBase SetBackgroundImage(Byte[] imageByteArray, double opacity);

        IPDFBuilderBase SetBackgroundColor(string hexCodeColor);
        
        IPDFBuilderBase SetDefaultFooter(Action<IFooterBuilder> footerAction);
    }
}
