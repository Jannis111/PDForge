using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces;

public interface IImageBuilder
{
    IImageBuilder SetDpi(int dpi);
    IImageBuilder SetPosition(float x, float y);
    IImageBuilder SetAlignment(Alignment alignment);
    IImageBuilder SetDimensions(int x1, int y1, int x2);
    IImageBuilder SetAbsoluteDimensions(int x1, int y1, int x2, int y2);
}