using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Document.Interfaces
{
    public interface IPDFBuilderBase
    {
        IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        IPDFBuilderBase SetMargins(float margin, Unit unit);

        IPDFBuilderBase SetDefaultHeader(Action<IHeaderBuilder> headerAction);

        IPDFBuilderBase SetDefaultFooter(Action<IFooterBuilder> footerAction);

        IPDFBuilderBase SetBackgroundImage(string imagePath);

        IPDFBuilderBase SetBackgroundImage(Stream imageStream);

        IPDFBuilderBase SetBackgroundImage(byte[] imageByteArray);

        IPDFBuilderBase SetBackgroundImage(string imagePath, double opacity);

        IPDFBuilderBase SetBackgroundImage(Stream imageStream, double opacity);

        IPDFBuilderBase SetBackgroundImage(byte[] imageByteArray, double opacity);

        IPDFBuilderBase SetBackgroundColor(string hexCodeColor);

        void SaveToFilePath(string filePath);

        void SaveToStream(Stream destinationStream);

        Stream SaveAsStream();

        byte[] SaveAsByteArray();

        void Preview();
    }
}
