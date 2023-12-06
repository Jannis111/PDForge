using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;
using System.Data.Common;

namespace PDForgeAPI.Document.Pages.Elements.Table
{
    public class Column : IColumnBuilder
    {
        internal float currentY;
        internal float currentX;
        internal SKColor backgroundColor = SKColor.Empty;
        internal float maxWidth;
        internal float borderLineWidth = 1;
        internal float columnPadding = 5f;
        internal SKColor tableLineColor = SKColors.Black;
        internal SKRect tableCell;

        public override void DrawColumn(SKCanvas canvas, float currentX, float startYPosition, float width)
        {
            if (maxWidth != 0 && width > maxWidth)
            {
                width = maxWidth;
            }
            else
            {
                maxWidth = width;
            }

            this.tableCell = calculateTableCell(currentX, startYPosition, width);

            DrawColumnBackground(canvas);

            DrawElements(canvas, currentX, startYPosition, width);

            DrawTableCell(canvas);
        }

        internal void DrawColumnInContainer(SKCanvas canvas, float xPosition, float yPosition, float maxHeight) {

            this.tableCell = new SKRect(xPosition, yPosition, xPosition + maxWidth, maxHeight);
            DrawColumnBackground(canvas);
            DrawElements(canvas, xPosition, yPosition, maxWidth);
            DrawTableCell(canvas);
        }

        private float DrawElements(SKCanvas canvas, float currentX, float startYPosition, float width)
            {
            var localCurrentY = startYPosition;
            foreach (var element in elements)
            {
                var container = CalculateSKRect(localCurrentY, currentX, width, element);
                element.Draw(canvas, container);
                localCurrentY += element.CalculateHeight(width - columnPadding * 2 - borderLineWidth);
            }
            return localCurrentY + columnPadding;
        }

        private void DrawColumnBackground(SKCanvas canvas)
        {
            if (backgroundColor != SKColor.Empty)
            {
                using var paint = new SKPaint();
                paint.Color = backgroundColor;
                canvas.DrawRect(tableCell, paint);
            }
        }

        internal SKRect calculateTableCell(float currentX, float startYPosition, float width)
        {
            var fakeCanvas = new SKCanvas(new SKBitmap(10000, 10000));
            var localCurrentY = DrawElements(fakeCanvas, currentX, startYPosition, width);

            if (localCurrentY == startYPosition)
            {
                if (currentY > startYPosition + borderLineWidth + columnPadding * 2)
                {
                    localCurrentY = currentY;
                }
                else
                {
                    localCurrentY += borderLineWidth + columnPadding * 2;
                }
            }

            if (localCurrentY < currentY)
            {
                localCurrentY = currentY;
            }

            return new SKRect(currentX, startYPosition, currentX + width, localCurrentY);
        }

        private void DrawTableCell(SKCanvas canvas)
        {
            using (var paint = new SKPaint())
            {
                paint.Style = SKPaintStyle.Stroke;
                paint.StrokeWidth = this.borderLineWidth;
                paint.Color = this.tableLineColor;

                canvas.DrawRect(this.tableCell, paint);
            }
        }

        public override float GetLastY()
        {
            return currentY;
        }

        public override IColumnBuilder SetBackgroundColor(string color)
        {
            this.backgroundColor = Colors.ToSKColor(color);
            return this;
        }

        internal override void SetBorderLineWidth(float borderLineWidth)
        {
            this.borderLineWidth = borderLineWidth;
        }

        public override IColumnBuilder SetColumnPadding(float columnPadding)
        {
            this.columnPadding = columnPadding;
            return this;
        }

        public override IColumnBuilder SetMaxWidth(float maxWidth, Unit unit)
        {
            this.maxWidth = unit switch
            {
                Unit.CM => maxWidth * 28.3464566929f,
                Unit.INCH => maxWidth * 72,
                _ => throw new NotImplementedException("The entered unit for the max width of a column does not exist")
            };
            return this;
        }

        internal override void SetTableLineColor(string tableLineColor)
        {
            this.tableLineColor = Colors.ToSKColor(tableLineColor);
        }

        private SKRect CalculateSKRect(float startY, float startX, float width, Element element)
        {
            var height = element.CalculateHeight(width - columnPadding * 2 - borderLineWidth);

            return new SKRect(startX + columnPadding + borderLineWidth/2, startY + borderLineWidth/2 + columnPadding, startX + width - columnPadding - borderLineWidth/2, startY + height + borderLineWidth/2);
        }

        /*
        internal float CalculateHeight(float width)
        {
            if (maxWidth != 0 && width > maxWidth)
            {
                width = maxWidth;
            }

            var calculatedHeigth = 0f;

            foreach (var element in elements)
            {
                calculatedHeigth += element.CalculateHeight(width);
            }

            return calculatedHeigth + columnPadding*2;
        }
        */  
    }
}
