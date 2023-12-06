using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;


namespace PDForgeAPI.Document.Pages.Components
{
    public class Header : ElementContainer, IHeaderBuilder
    {
        internal float margin = 144f;

        public Header()
        {
        }
        
        public IHeaderBuilder AddHeader(Action<IHeaderBuilder> headerAction)
        {
            return this;
        }
        
        public IHeaderBuilder SetMargins(float margin, Unit unit)
        {

          

            switch (unit)
            {
                case Unit.CM:
                    this.margin = (float) (margin * 28.3464566929);
                    break;
                case Unit.INCH:
                    this.margin = margin * 72;
                    break;
                
            };

            if ((unit == Unit.INCH && this.margin >= (5 * 72)) || (unit ==  Unit.CM && this.margin >= (5 * 28.3464566929)))
            {
                throw new ArgumentException("Margin must be smaller than 5", nameof(margin));
            }

            return this;
        }

        public new IHeaderBuilder AddText(string text, Action<ITextBuilder> action)
        {
            base.AddText(text, action);
            return this;
        }

        public new IHeaderBuilder AddImage(SKImage image, Action<IImageBuilder> configureText)
        {
            base.AddImage(image, configureText);
            return this;
        }
  
        public new IHeaderBuilder AddImage(byte[] image, Action<IImageBuilder> configureText)
        {
            base.AddImage(image, configureText);
            return this;
        }

        public new IHeaderBuilder AddImage(FileStream image, Action<IImageBuilder> configureText)
        {
            base.AddImage(image, configureText);
            return this;
        }


    }
}

