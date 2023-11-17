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

		private int styling;

		private int size;

        public object? GetStyling()
        {
            throw new NotImplementedException();
        }

        public void SetAlignment(SKTextAlign left)
        {
            throw new NotImplementedException();
        }
    }
}

