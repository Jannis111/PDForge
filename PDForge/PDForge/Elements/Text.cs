namespace PDForge.Elements
{
    using SkiaSharp;
    using System;


    public class Text : Element, ITextBuilder
    {
        private SKPaint styling;
        private string content;
        internal bool isUnderlined = false;
        internal bool isStrikethrough = false;
        internal Alignment alignment = Alignment.Left;


        public Text(string text)
        {
            this.content = text;
            this.styling = new SKPaint();
        }

        public SKPaint Styling => styling;


        public ITextBuilder SetAlignment(Alignment alignment)
        {
            this.alignment = alignment;
            switch (alignment)
            {
                case Alignment.Left:
                    styling.TextAlign = SKTextAlign.Left;
                    break;
                case Alignment.Right:
                    styling.TextAlign = SKTextAlign.Right;
                    break;
                case Alignment.Center:
                    styling.TextAlign = SKTextAlign.Center;
                    break;
            }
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
            var currentFont = styling.Typeface.FamilyName;
            var italicFont = SKTypeface.FromFamilyName(currentFont, SKFontStyle.Italic);
            styling.Typeface = italicFont;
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

        public override void Draw(SKCanvas canvas)
        {
            var position = new SKPoint(0, styling.FontSpacing);
            switch (alignment)
            {
                case Alignment.Center:
                    var center = canvas.LocalClipBounds.Width / 2;
                    position = new SKPoint(center, styling.FontSpacing);
                    break;
                case Alignment.Right:
                    var right = canvas.LocalClipBounds.Width;
                    position = new SKPoint(right, styling.FontSpacing);
                    break;
            }
            
            canvas.DrawText(content, position, styling);

            float textWidth = styling.MeasureText(content);

            if (isUnderlined || isStrikethrough)
            {
                float lineHeight = styling.TextSize * 0.5f;
                float lineY = position.Y + lineHeight;

                if (isUnderlined)
                {
                    canvas.DrawLine(position.X, lineY, position.X + textWidth, lineY, styling);
                }

                if (isStrikethrough)
                {
                    float strikeY = position.Y - lineHeight / 2;
                    styling.StrokeWidth = lineHeight / 8;
                    canvas.DrawLine(position.X, strikeY, position.X + textWidth, strikeY, styling);
                }
            }
        }
    }
}



