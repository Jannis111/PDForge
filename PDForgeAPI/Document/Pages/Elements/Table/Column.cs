using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages.Elements.Interfaces;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDForgeAPI.Document.Pages.Elements.Table
{
    public class Column : IColumnBuilder
    {
        private float currentY;
        internal SKColor backgroundColor = 0;
        internal float maxWidth;
        internal float borderLineWidth = 1;

        public override void DrawColumn(SKCanvas canvas, float currentX, float startYPosition, float width)
        {
            currentY = startYPosition;

            if (maxWidth != 0 && width > maxWidth)
            {
                width = maxWidth;
            }

            foreach (var element in elements)
            {
                var container = CalculateSKRect(currentY, currentX, width, element);
                element.Draw(canvas, container);
                currentY = element.GetLastY();
            }

            var height = currentY - startYPosition;
            DrawTableCell(canvas, currentX, startYPosition, width, height);
        }

        private void DrawTableCell(SKCanvas canvas, float startX, float startY, float width, float height)
        {
            if (backgroundColor != 0)
            {
                using var paint = new SKPaint();
                paint.Color = backgroundColor;
                canvas.DrawRect(new SKRect(startX, startY, startX + width, startY + height), paint);
            }

            using (var paint = new SKPaint())
            {
                paint.Style = SKPaintStyle.Stroke;
                paint.StrokeWidth = this.borderLineWidth;
                paint.Color = SKColors.Black;

                canvas.DrawRect(new SKRect(startX, startY, startX + width, startY + height), paint);
            }
        }

        public override float GetLastY()
        {
            return currentY;
        }

        public override IColumnBuilder SetBackgroundColor(string color)
        {
            this.backgroundColor = SKColor.Parse(color);
            return this;
        }

        public override void SetBorderLineWidth(float borderLineWidth)
        {
            this.borderLineWidth = borderLineWidth;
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

        private SKRect CalculateSKRect(float currentY, float currentX, float width, Element element)
        {
            var height = element.CalculateHeight(width);
            
            return new SKRect(currentX, currentY, currentX + width, currentY + height);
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

            return calculatedHeigth;
        }
    }
}
