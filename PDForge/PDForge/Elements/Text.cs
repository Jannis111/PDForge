namespace PDForge.Elements
{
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

            float maxWidth = canvas.LocalClipBounds.Width;
            var lines = SplitTextIntoLines(content, maxWidth, styling);

            foreach (var line in lines)
            {
                canvas.DrawText(line, position, styling);

                // Draw underline or strikethrough if necessary
                DrawTextDecorations(canvas, line, position);

                // Move to the next line
                position.Y += styling.FontSpacing;
            }
        }

        private void DrawTextDecorations(SKCanvas canvas, string text, SKPoint position)
        {
            float textWidth = styling.MeasureText(text);
            float lineHeight = styling.TextSize * 0.3f;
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

        private List<string> SplitTextIntoLines(string text, float maxWidth, SKPaint paint)
        {
            var words = text.Split(' ');
            var lines = new List<string>();
            var currentLine = "";

            foreach (var word in words)
            {
                var testLine = currentLine + (currentLine.Length > 0 ? " " : "") + word;
                var metrics = paint.MeasureText(testLine);

                if (metrics > maxWidth)
                {
                    lines.Add(currentLine);
                    currentLine = word;
                }
                else
                {
                    currentLine = testLine;
                }
            }

            if (currentLine.Length > 0)
            {
                lines.Add(currentLine);
            }

            return lines;
        }

    }
}



