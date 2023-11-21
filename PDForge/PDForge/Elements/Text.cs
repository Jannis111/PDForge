namespace PDForge.Elements
{
    using System;
    using System.Drawing;
    using System.Reflection.Metadata;
    using SkiaSharp;
    

    public class Text : ITextBuilder
	{
		private SKPaint styling;
        private string content;
        private bool isUnderlined = false;
        private bool isStrikethrough = false;

        public Text(string text)
        {
            this.content = text;
            this.styling = new SKPaint();
        }

        public SKPaint Styling => styling;


        public ITextBuilder SetAlignment(SKTextAlign sKTextAlign)
        {
            styling.TextAlign = sKTextAlign;
            return this;
        }

        public ITextBuilder SetBold()
        {
            styling.FakeBoldText = true;
            return this;
        }

        public ITextBuilder SetFont(string font)
        {
            if (!Fonts.IsValidFont(font))
            {
                throw new ArgumentException($"Invalid font: {font}. Please use a predefined font by calling for example 'Fonts.Arial'.");
            }

            var fontFamily = SKTypeface.FromFamilyName(font);
            styling.Typeface = fontFamily;
            return this;
        }


        public ITextBuilder SetTextColor(string color)
        {
            styling.Color = Colors.ToSKColor(color);
            return this;
        }

        public ITextBuilder SetTextSize(int size)
        {
            styling.TextSize = size;
            return this;
        }

        public ITextBuilder SetItalics()
        {

            return this;
        }

        public ITextBuilder SetStrikethrough()
        {
            isStrikethrough = true;
            return this;
        }

        public ITextBuilder SetUnderline()
        {
            isUnderlined = true;
            return this;
        }

        public void Draw(SKCanvas canvas, SKPoint position)
        {
            // Draw the text
            canvas.DrawText(content, position, styling);

            // Measure the text width
            float textWidth = styling.MeasureText(content);

            // Draw underline and strikethrough if needed
            if (isUnderlined || isStrikethrough)
            {
                float lineHeight = styling.TextSize * 0.1f; // Line height can be adjusted as needed
                float lineY = position.Y + lineHeight;

                if (isUnderlined)
                {
                    canvas.DrawLine(position.X, lineY, position.X + textWidth, lineY, styling);
                }

                if (isStrikethrough)
                {
                    float strikeY = position.Y - lineHeight / 2;
                    canvas.DrawLine(position.X, strikeY, position.X + textWidth, strikeY, styling);
                }
            }
        }
    }
}



