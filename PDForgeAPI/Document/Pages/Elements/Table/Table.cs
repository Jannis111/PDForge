using PDForgeAPI.Document.Pages.Elements.Interfaces;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Elements.Table
{
    public class Table : Element, ITableBuilder
    {
        internal List<Row> rows = new();
        internal float borderLineWidth = 1;
        private float lastYPosition;

        public float CalculateHeight(float width)
        {
            var calculatedHeigth = 0f;

            foreach (var row in rows)
            {
                foreach (var column in row.columns)
                {
                    var columnWidth = width / row.columns.Count;
                    calculatedHeigth += column.CalculateHeight(columnWidth);
                }
            }

            return calculatedHeigth;
        }

        public void Draw(SKCanvas canvas, float lastYPosition, float margin)
        {
            var currentY = lastYPosition;

            foreach (var row in rows)
            {
                row.SetBorderLineWidth(borderLineWidth);
                row.DrawColumns(canvas, currentY, margin);
                currentY = row.GetLastY();

                if (currentY > canvas.LocalClipBounds.Height - margin)
                {
                    throw new IOException("Table is too big to fit on the page with given margins");
                }
            }

            this.lastYPosition = currentY;
        }

        public void Draw(SKCanvas canvas, SKRect container)
        {
            var currentY = container.Top;

            foreach (var row in rows)
            {
                row.SetBorderLineWidth(borderLineWidth);
                row.DrawColumnsInContainer(canvas, container);
                currentY = row.GetLastY();

                if (currentY > canvas.LocalClipBounds.Height - margin)
                {
                    throw new IOException("Table is too big to fit on the page with given margins");
                }
            }

            this.lastYPosition = currentY;
        }

        public float GetLastY()
        {
            return lastYPosition;
        }

        public ITableBuilder Row(Action<IRowBuilder> action)
        {
            var rowBuilder = new Row();
            action(rowBuilder);
            rows.Add(rowBuilder);
            return this;
        }

        public ITableBuilder SetBorderLineWidth(float borderLineWidth)
        {
            this.borderLineWidth = borderLineWidth;
            return this;
        }
    }
}

