using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;


namespace PDForgeAPI.Document.Pages.Components
{
    public class Header : ElementContainer, IHeaderBuilder
    {
        public Header()
        {
        }
        
        public void AddHeader(Action<object> action)
        {
            throw new NotImplementedException();
        }
        
        public IHeaderBuilder SetMargin(int margin)
        { 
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
        
    }
}

