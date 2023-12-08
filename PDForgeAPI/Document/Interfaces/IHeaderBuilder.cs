namespace PDForgeAPI.Document.Interfaces;

public abstract class IHeaderBuilder : ElementContainer
{
    public abstract IHeaderBuilder SetMargins(float margin, Unit unit);

}