namespace PDForge.Elements
{
    using System;
    using System.Drawing;
    using SkiaSharp;

    public class Text : Element
	{
		private SKPaint styling;

        public Text()
        {
            this.styling = new SKPaint();
        }

        public SKPaint GetStyling()
        {
            return styling;
        }

        public void SetAlignment(SKTextAlign left)
        {
            throw new NotImplementedException();
        }

        public void SetBold()
        {
            throw new NotImplementedException();
        }

        public void SetFont(SKTypeface font)
        {
            throw new NotImplementedException();
        }

        public void SetItalics()
        {
            throw new NotImplementedException();
        }

        public void SetStrikethrough()
        {
            throw new NotImplementedException();
        }

        public void SetTextColor(SKColor color)
        {
            throw new NotImplementedException();
        }

        public void SetTextSize(int v)
        {
            throw new NotImplementedException();
        }

        public void SetUnderline()
        {
            throw new NotImplementedException();
        }
    }
}

