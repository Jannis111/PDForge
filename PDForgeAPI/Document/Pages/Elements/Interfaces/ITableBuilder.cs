using PDForgeAPI.Document.Pages.Elements.Table;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces;

public interface ITableBuilder
{
    public ITableBuilder Row(Action<IRowBuilder> action);
    public ITableBuilder SetBorderLineWidth(float borderLineWidth);
}