namespace PDForge.Elements
{
    using System;
    using System.Drawing;
    using SkiaSharp;

	public class Text : Element
	{
        private SKPaint currentStyling;

		private int font;

		private Color color;

		private int weight;

		private int styling;

		private int size;

        public Text()
        {

            currentStyling = new SKPaint();
        }

        public SKPaint GetPaint()
        {
            return currentStyling;
                }

        public void SetAlignment(SKTextAlign center)
        {
            throw new NotImplementedException();
        }

        public void SetBold()
        {
            throw new NotImplementedException();
        }

        public void SetFont(global::SkiaSharp.SKTypeface font)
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

        public void SetTextColor(global::SkiaSharp.SKColor color)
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

