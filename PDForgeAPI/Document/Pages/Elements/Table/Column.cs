using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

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

            DrawColumnBackground(canvas, currentX, startYPosition, width);

            var newYPosition = DrawElements(canvas, currentX, startYPosition, width);

            if (newYPosition == startYPosition)
            {
                if (currentY < startYPosition + borderLineWidth + columnPadding * 2)
                {
                    currentY = startYPosition + borderLineWidth + columnPadding * 2;
                }

            } else if (newYPosition > currentY)
            {
                currentY = newYPosition;
            }

            var height = currentY - startYPosition;

            DrawTableCell(canvas, currentX, startYPosition, width, height);
        }

        private float DrawElements(SKCanvas canvas, float currentX, float startYPosition, float width)
        {
            var localCurrentY = startYPosition;
            foreach (var element in elements)
            {
                var container = CalculateSKRect(localCurrentY, currentX, width, element);
                canvas.DrawRect(container, new SKPaint() { Color = SKColors.Red, Style = SKPaintStyle.Stroke });
                element.Draw(canvas, container);
                localCurrentY = element.GetLastY() + columnPadding;
            }
            return localCurrentY;
        }

        private void DrawColumnBackground(SKCanvas canvas, float currentX, float startYPosition, float width)
        {
            var localCurrentY = DrawElements(canvas, currentX, startYPosition, width);

            if (backgroundColor != SKColor.Empty)
            {
                using var paint = new SKPaint();
                paint.Color = backgroundColor;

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
                canvas.DrawRect(new SKRect(currentX, startYPosition, currentX + width, localCurrentY), paint);
            }
        }

        private void DrawTableCell(SKCanvas canvas, float startX, float startY, float width, float height)
        {
            using (var paint = new SKPaint())
            {
                paint.Style = SKPaintStyle.Stroke;
                paint.StrokeWidth = this.borderLineWidth;
                paint.Color = this.tableLineColor;

                canvas.DrawRect(new SKRect(startX, startY, startX + width, startY + height), paint);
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

        private SKRect CalculateSKRect(float currentY, float currentX, float width, Element element)
        {
            var height = element.CalculateHeight(width - columnPadding * 2 - borderLineWidth) + 2 * columnPadding;

            return new SKRect(currentX + columnPadding + borderLineWidth/2, currentY + columnPadding + borderLineWidth/2, currentX + width - columnPadding - borderLineWidth/2, currentY + height + columnPadding + borderLineWidth/2);
        }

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

            return calculatedHeigth + columnPadding * 2;
        }
    }
}
