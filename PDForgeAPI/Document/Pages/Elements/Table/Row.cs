using PDForgeAPI.Document.Pages.Elements.Interfaces;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDForgeAPI.Document.Pages.Elements.Table
{
    public class Row : IRowBuilder
    {
        internal List<Column> columns = new();
        private float currentY;
        private float borderLineWidth = 1;

        public IRowBuilder Column(Action<IColumnBuilder> action)
        {
            var columnBuilder = new Column();
            action(columnBuilder);
            columns.Add(columnBuilder);
            return this;
        }

        public void DrawColumns(SKCanvas canvas, float currentY, float margin)
        {
            var currentX = margin;

            foreach (var column in columns)
            {   
                var width = CalculateColumnWidth(canvas, margin);
                column.DrawColumn(canvas, currentX, currentY, width);
                currentX += width;
                currentY = column.GetLastY();
            }
        }

        private float CalculateColumnWidth(SKCanvas canvas, float margin)
        {
            var pageWidth = canvas.LocalClipBounds.Width - margin * 2;
            return pageWidth / columns.Count;
        }

        public float GetLastY()
        {
            throw new NotImplementedException();
        }

        public void SetBorderLineWidth(float borderLineWidth)
        {
            throw new NotImplementedException();
        }
    }
}
