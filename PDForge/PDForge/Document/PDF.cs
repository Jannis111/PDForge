using PDForge.Document.Page;
using SkiaSharp;

namespace PDForge.Document
{
    public class PDF : IPDFBuilder
	{
		private int nPages;

		private float width;

		private float height;

		private string path;

		public SKDocument document { get; set; }

		private IPageBuilder iPageBuilder;

		public SKRect margin { get; set; } = new SKRect(72, 72, (float)523.44, (float)523.44);

		public PDF()
		{
		}

		public IPDFBuilder SetDocumentName(string name)
		{
			return null;
		}

		public IPDFBuilder SetFilePath(string path)
		{
			return null;
		}

		public IPDFBuilder AddPage(Action<IPageBuilder> action)
		{
			var page = document.BeginPage(width, height, margin);
			var pageBuilder = new Page.Page(page);
			action(pageBuilder);
			document.EndPage();
			return this;
		}

		public IPDFBuilder SetDimensions(float length, float width, Unit unit)
		{
			return null;
		}

		public IPDFBuilder GeneratePDF()
		{
			return null;
		}

        public IPDFBuilder SetMargins(float margin, Unit unit)
        {
			var marginInPoints = CalculateMargin(margin, unit);
			this.margin = CalculateSKRect(marginInPoints);
			return this;
        }

		private float CalculateMargin(float margin, Unit unit)
		{
			switch (unit)
			{
				case Unit.CM:
					return margin* 28.3464566929f;
				case Unit.INCH:
					return margin*72;
			}
			return 0;
        }

		private SKRect CalculateSKRect(float marginInPoints)
		{
			var leftX = marginInPoints;
			var leftY = marginInPoints;
			var rightX = width - marginInPoints;
			var rightY = height - marginInPoints;

			return new SKRect(leftX, leftY, rightX, rightY);
		}
    }
}
