namespace PDForge.Elements
{
    using System;
    using System.Drawing;
    using SkiaSharp;
    

    public class Text : ITextBuilder
	{
		private SKPaint styling;

        public Text()
        {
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

        public ITextBuilder SetUnderline()
        {
            return this;
        }

        public ITextBuilder SetItalics()
        {

            return this;
        }

        public ITextBuilder SetStrikethrough()
        {
            return this;
        }
    }
}

