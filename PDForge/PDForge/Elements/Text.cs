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
            var fontFamily = SKTypeface.FromFamilyName(font);
            styling.Typeface = fontFamily;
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

        public ITextBuilder SetTextColor(SKColor color)
        {
            return this;
        }

        public ITextBuilder SetTextSize(int v)
        {
            return this;
        }

        public ITextBuilder SetUnderline()
        {
            return this;
        }
    }
}

