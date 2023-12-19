using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Components.Interfaces;

public abstract class IHeaderBuilder : ElementContainer
{
    public abstract IHeaderBuilder SetMargins(float margin, Unit unit);

}