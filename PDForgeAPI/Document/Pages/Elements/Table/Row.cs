using PDForgeAPI.Document.Pages.Elements.Interfaces;
using SkiaSharp;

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
                var width = CalculateColumnWidth(canvas.LocalClipBounds.Width - 2 * margin);
                column.SetBorderLineWidth(borderLineWidth);

                var elementsHeight = 0f;
                foreach (var element in column.elements)
                {
                    elementsHeight += element.CalculateHeight(width);
                }
                if (elementsHeight + currentY > canvas.LocalClipBounds.Height - margin)
                {
                    throw new ArgumentException("Table with given elements is too big to fit on this page");
                }

                column.DrawColumn(canvas, currentX, currentY, width);
                currentX += width;

                if (this.currentY < column.GetLastY())
                {
                    this.currentY = column.GetLastY();
                }
            }
        }

        public void DrawColumnsInContainer(SKCanvas canvas, SKRect container)
        {
            var currentX = container.Left;
            var currentY = container.Top;

            foreach (var column in columns)
            {
                var width = CalculateColumnWidth(container.Width);
                column.SetBorderLineWidth(borderLineWidth);

                var elementsHeight = 0f;
                foreach (var element in column.elements)
                {
                    elementsHeight += element.CalculateHeight(width);
                }
                if (elementsHeight + currentY > container.Bottom)
                {
                    throw new ArgumentException("Table with given elements is too big to fit in this container");
                }

                column.DrawColumn(canvas, currentX, currentY, width);
                currentX += width;

                if (this.currentY < column.GetLastY())
                {
                    this.currentY = column.GetLastY();
                }
            }
        }

        private float CalculateColumnWidth(float width)
        {
            return width / columns.Count;
        }

        public float GetLastY()
        {
            return currentY;
        }

        public void SetBorderLineWidth(float borderLineWidth)
        {
            this.borderLineWidth = borderLineWidth;
        }
    }
}
