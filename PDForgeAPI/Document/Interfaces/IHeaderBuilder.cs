using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.Document.Interfaces;

public interface IHeaderBuilder
{

    IHeaderBuilder AddHeader(Action<IHeaderBuilder> header);

    IHeaderBuilder SetMargins(float margin, Unit unit);

}