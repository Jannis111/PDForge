using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces
{
    public interface IRowBuilder
    {
        public IRowBuilder Column(Action<IColumnBuilder> action);
        public float GetLastY();
        public void SetBorderLineWidth(float borderLineWidth);

        public void DrawColumns(SKCanvas canvas, float currentY, float margin);
    }
}
