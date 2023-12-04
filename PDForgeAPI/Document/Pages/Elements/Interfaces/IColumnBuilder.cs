using PDForgeAPI.Document.Interfaces;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces
{
    public abstract class IColumnBuilder : ElementContainer
    {
        public abstract void DrawColumn(SKCanvas canvas, float currentX, float startYPosition, float width);
        public abstract float GetLastY(); 
        public abstract IColumnBuilder SetBackgroundColor(string color);
        public abstract IColumnBuilder SetMaxWidth(float maxWidth, Unit unit);
        public abstract void SetBorderLineWidth(float borderLineWidth);
    }
}
