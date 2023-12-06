using PDForgeAPI.Document.Pages.Elements.Interfaces;
using SkiaSharp;
using System.ComponentModel;

namespace PDForgeAPI.Document.Pages.Elements.Table
{
    public class Row : IRowBuilder
    {
        internal List<Column> columns = new();
        private float currentY;
        private float borderLineWidth = 1;
        internal string tableLineColor = "#000000";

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

            CalculateAllColumnWidths(canvas.LocalClipBounds.Width - 2 * margin);

            var maxHeight = CalculateAllColumnMaxHeight();

            foreach (var column in columns)
            {
                column.SetBorderLineWidth(borderLineWidth);
                column.SetTableLineColor(tableLineColor);
                column.currentY = maxHeight + currentY;

                var elementsHeight = 0f;
                foreach (var element in column.elements)
                {
                    elementsHeight += element.CalculateHeight(column.maxWidth);
                }
                if (elementsHeight + currentY > canvas.LocalClipBounds.Height - margin)
                {
                    throw new ArgumentException("Table with given elements is too big to fit on this page");
                }

                column.DrawColumn(canvas, currentX, currentY, column.maxWidth);
                currentX += column.maxWidth;
                
                if (this.currentY < column.GetLastY())
                {
                    this.currentY = column.GetLastY();
                }
                
            }
        }
        public void DrawColumnsInContainer(SKCanvas canvas, float xPosition, float yPosition, float width)
        {
            CalculateAllColumnWidths(width);

            var maxHeight = CalculateAllColumnMaxHeight();

            foreach (var column in columns)
            {
                column.SetBorderLineWidth(borderLineWidth);
                column.SetTableLineColor(tableLineColor);
                var height = maxHeight + yPosition;

                column.DrawColumnInContainer(canvas, xPosition, yPosition, height);
                
                xPosition += column.maxWidth;

                
                /*
                column.SetBorderLineWidth(borderLineWidth);
                column.SetTableLineColor(tableLineColor);
                column.currentY = maxHeight + this.currentY; //+ yPosition

                column.DrawColumn(canvas, xPosition, yPosition, column.maxWidth);
                xPosition += column.maxWidth;
                

                if (this.currentY < column.GetLastY())
                {
                    this.currentY = column.GetLastY();
                }
                */
            }

        }

        internal float CalculateAllColumnMaxHeight()
        {
            var maxHeight = 0f;
            foreach (var column in columns)
            {
                var height = column.calculateTableCell(0, 0, column.maxWidth).Bottom;

                if (height == 0)
                {
                    height = column.columnPadding*2;
                }
                if (height > maxHeight)
                {
                    maxHeight = height;
                }
            }
            return maxHeight;
        }

        /*
        public void DrawColumnsInContainer(SKCanvas canvas, SKRect container)
        {
            var currentX = container.Left;
            var currentY = container.Top;

            CalculateAllColumnWidths(container.Width);

            var maxHeight = CalculateAllColumnMaxHeight();

            foreach (var column in columns)
            {
                column.SetBorderLineWidth(borderLineWidth);
                column.SetTableLineColor(tableLineColor);
                column.currentY = maxHeight + currentY;

                var elementsHeight = 0f;
                foreach (var element in column.elements)
                {
                    elementsHeight += element.CalculateHeight(column.maxWidth);
                }
                if (elementsHeight + currentY > container.Bottom)
                {
                    throw new ArgumentException("Table with given elements is too big to fit in this container");
                }

                column.DrawColumn(canvas, currentX, currentY, column.maxWidth);
                currentX += column.maxWidth;

                if (this.currentY < column.GetLastY())
                {
                    this.currentY = column.GetLastY();
                }
            }
        }
        */

        internal void CalculateAllColumnWidths(float width)
        {
            var totalWidth = 0f;
            List<Column> columnsWithoutMaxWidth = new();

            foreach (var column in columns)
            {
                if (column.maxWidth == 0)
                {
                    columnsWithoutMaxWidth.Add(column);
                }
                totalWidth += column.maxWidth;
            }

            if (columnsWithoutMaxWidth.Count > 0)
            {
                var widthForColumnsWithoutMaxWidth = (width - totalWidth) / columnsWithoutMaxWidth.Count;
                foreach (var column in columnsWithoutMaxWidth)
                {
                    column.maxWidth = widthForColumnsWithoutMaxWidth;
                }
            }
        }

        public float GetLastY()
        {
            return currentY;
        }

        public void SetBorderLineWidth(float borderLineWidth)
        {
            this.borderLineWidth = borderLineWidth;
        }

        public void SetTableLineColor(string tableLineColor)
        {
            this.tableLineColor = tableLineColor;
        }
    }
}
