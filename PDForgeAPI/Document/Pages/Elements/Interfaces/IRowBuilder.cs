using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces
{
    public interface IRowBuilder
    {
        public IRowBuilder Column(Action<IColumnBuilder> action);
        public float GetLastY();
        public void SetBorderLineWidth(float borderLineWidth);

        public void DrawColumns(SKCanvas canvas, float currentY, float margin);

        public void DrawColumnsInContainer(SKCanvas canvas, float xPosition, float yPosition, float width);
        public void SetTableLineColor(string tableLineColor);
    }
}
