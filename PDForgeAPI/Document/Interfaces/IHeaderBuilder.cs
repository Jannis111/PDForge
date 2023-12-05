using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.Document.Interfaces;

public interface IHeaderBuilder
{
    IHeaderBuilder AddText(string text, Action<ITextBuilder> action);

    IHeaderBuilder AddImage(SKImage image, Action<IImageBuilder> action);

    IHeaderBuilder SetMargins(float margin, Unit unit);
    
}