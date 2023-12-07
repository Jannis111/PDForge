using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.Document.Interfaces;

public abstract class IHeaderBuilder : ElementContainer
{

    //IHeaderBuilder AddElements(Action<ElementContainer> configureHeader);

    //ITextBuilder AddText(string text, Action<ITextBuilder> action);

    public abstract IHeaderBuilder AddHeader(Action<IHeaderBuilder> header);

    public abstract IHeaderBuilder SetMargins(float margin, Unit unit);

}