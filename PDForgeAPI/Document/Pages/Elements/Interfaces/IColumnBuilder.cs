using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces
{
    public abstract class IColumnBuilder : ElementContainer
    {
        public abstract void DrawColumn(SKCanvas canvas, float currentX, float startYPosition, float width);
        public abstract float GetLastY();
        public abstract IColumnBuilder SetBackgroundColor(string color);
        public abstract IColumnBuilder SetMaxWidth(float maxWidth, Unit unit);
        public abstract IColumnBuilder SetColumnPadding(float columnPadding);
        internal abstract void SetBorderLineWidth(float borderLineWidth);
        internal abstract void SetTableLineColor(string tableLineColor);
    }
}
