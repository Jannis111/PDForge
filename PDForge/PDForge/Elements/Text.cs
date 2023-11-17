namespace PDForge.Elements
{
    using System;
    using System.Drawing;
    using SkiaSharp;

    public class Text : Element
	{
		private int font;

		private Color color;

		private int weight;

		private SKPaint styling;

		private int size;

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

        public void SetFont(SKTypeface font)
        {
            throw new NotImplementedException();
        }

        public void SetTextSize(int v)
        {
            throw new NotImplementedException();
        }
    }
}

