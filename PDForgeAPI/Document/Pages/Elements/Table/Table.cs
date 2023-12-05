using PDForgeAPI.Document.Pages.Elements.Interfaces;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Elements.Table
{
    public class Table : Element, ITableBuilder
    {
        internal List<Row> rows = new();
        internal float borderLineWidth = 1;
        private float lastYPosition;
        internal string tableLinecolor = "#000000";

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
            if (rows.Count == 0)
            {
                throw new ArgumentException("Table must have at least one row");
            }

            var currentY = lastYPosition;

            foreach (var row in rows)
            {
                row.SetBorderLineWidth(borderLineWidth);
                row.SetTableLineColor(tableLinecolor);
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
            if (rows.Count == 0)
            {
                throw new ArgumentException("Table must have at least one row");
            }

            var currentY = container.Top;

            foreach (var row in rows)
            {
                row.SetBorderLineWidth(borderLineWidth);
                row.SetTableLineColor(tableLinecolor);
                row.DrawColumnsInContainer(canvas, container);
                currentY = row.GetLastY();

                if (currentY > container.Bottom)
                {
                    throw new IOException("Table is too big to fit in the given container");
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

            if (rowBuilder.columns.Count == 0)
            {
                var emptyColumn = new Column();
                rowBuilder.columns.Add(emptyColumn);
            }

            rows.Add(rowBuilder);
            return this;
        }

        public ITableBuilder SetBorderLineWidth(float borderLineWidth)
        {
            this.borderLineWidth = borderLineWidth;
            return this;
        }

        public ITableBuilder SetTableLineColor(string color)
        {
            this.tableLinecolor = color;
            return this;
        }
    }
}

