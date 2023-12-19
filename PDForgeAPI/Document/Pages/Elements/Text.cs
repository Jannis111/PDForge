using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;
using static PDForgeAPI.Utility.Colors;

namespace PDForgeAPI.Document.Pages.Elements
{
    public class Text : Element, ITextBuilder
    {
        private SKPaint styling;
        internal string content;
        internal bool isUnderlined = false;
        internal bool isStrikethrough = false;
        internal Alignment alignment = Alignment.Left;
        internal float lastYPosition;


        public Text(string text)
        {

            content = text;
            styling = new SKPaint
            {
                Typeface = SKTypeface.FromFamilyName(Fonts.Arial)
            };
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
            styling.Color = ToSKColor(color);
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

        public void Draw(SKCanvas canvas, float lastYPosition, float margin)
        {
            var position = new SKPoint(margin, lastYPosition);
            switch (alignment)
            {
                case Alignment.Center:
                    position.X = canvas.LocalClipBounds.Width / 2;
                    break;
                case Alignment.Right:
                    position.X = canvas.LocalClipBounds.Width - margin;
                    break;
            }

            float maxWidth = canvas.LocalClipBounds.Width - margin * 2;
            var lines = SplitTextIntoLines(content, maxWidth, styling);

            foreach (var line in lines)
            {
                if (position.Y > canvas.LocalClipBounds.Height)
                {
                    throw new ArgumentException("Text is too big for this page, change the dimensions of this page!");
                }
                canvas.DrawText(line, position, styling);

                // Draw underline or strikethrough if necessary
                DrawTextDecorations(canvas, line, position);

                // Move to the next line if there is one left
                position.Y += styling.FontSpacing;
            }

            // Update the last Y position to the end of the last line of text
            this.lastYPosition = position.Y;
        }

        public void Draw(SKCanvas canvas, SKRect container)
        {
            var position = new SKPoint(container.Left, container.Top + styling.FontSpacing);
            switch (alignment)
            {
                case Alignment.Center:
                    position.X += container.Width / 2;
                    break;
                case Alignment.Right:
                    position.X += container.Width;
                    break;
            }

            var lines = SplitTextIntoLines(content, container.Width, styling);

            foreach (var line in lines)
            {

                if (position.Y > container.Bottom)
                {
                    throw new ArgumentException($"Text: '{content}' is too big for this container, change the dimensions of the field that contains this text!");
                }

                canvas.DrawText(line, position, styling);

                // Draw underline or strikethrough if necessary
                DrawTextDecorations(canvas, line, position);

                // Move to the next line if there is one left
                position.Y += styling.FontSpacing;
            }

            // Update the last Y position to the end of the last line of text
            lastYPosition = position.Y;
        }

        private void DrawTextDecorations(SKCanvas canvas, string text, SKPoint position)
        {
            float textWidth = styling.MeasureText(text);
            float lineHeight = styling.TextSize * 0.2f;
            float lineY = position.Y + lineHeight;

            if (isUnderlined)
            {
                float underlineX = position.X;

                switch (alignment)
                {
                    case Alignment.Left:
                        canvas.DrawLine(position.X, lineY, position.X + textWidth, lineY, styling);
                        break;
                    case Alignment.Center:
                        underlineX -= textWidth / 2;
                        float underlineX2 = position.X + textWidth / 2;
                        canvas.DrawLine(underlineX, lineY, underlineX2, lineY, styling);
                        break;
                    case Alignment.Right:
                        underlineX -= textWidth;
                        canvas.DrawLine(underlineX, lineY, position.X, lineY, styling);
                        break;
                }
            }

            if (isStrikethrough)
            {
                float strikeY = position.Y - lineHeight;
                float underlineX = position.X;

                switch (alignment)
                {
                    case Alignment.Left:
                        canvas.DrawLine(position.X, strikeY, position.X + textWidth, strikeY, styling);
                        break;
                    case Alignment.Center:
                        underlineX -= textWidth / 2;
                        float underlineX2 = position.X + textWidth / 2;
                        canvas.DrawLine(underlineX, strikeY, underlineX2, strikeY, styling);
                        break;
                    case Alignment.Right:
                        underlineX -= textWidth;
                        canvas.DrawLine(underlineX, strikeY, position.X, strikeY, styling);
                        break;
                }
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
                if (paint.MeasureText(currentLine) > maxWidth)
                {
                    throw new ArgumentException($"Text: '{content}' is too big for this container, try breaking the text up in words or lower the textsize!");
                }
                else
                {
                    lines.Add(currentLine);
                }
            }

            return lines;
        }

        public float GetLastY()
        {
            return lastYPosition;
        }

        public float CalculateHeight(float width)
        {
            var calculatedHeight = 0f;
            var lines = SplitTextIntoLines(content, width, styling);

            foreach (var line in lines)
            {
                calculatedHeight += styling.FontSpacing;
            }

            return calculatedHeight + styling.FontSpacing;
        }

        public float Render(SKCanvas canvas, float currentVerticalPosition, float margin)
        {
            Draw(canvas, currentVerticalPosition, margin);
            return GetLastY();
        }
    }
}


