using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber;

public class PageNumber : IPageNumberBuilder, Element
{
    internal int pageNr;
    internal String pageNumberText;
    
    public PageNumber(int pageNr)
    {
        this.pageNr = pageNr;
    }
    
   public IPageNumberBuilder AddPageNumberText(string text, Action <ITextBuilder> textConfiguration)
   {
       var pageNumberText = new Text(text);
       pageNumberText.SetAlignment(Alignment.Center);
       textConfiguration(pageNumberText);
       return this;
   }

   public void Draw(SKCanvas canvas, float lastYPosition, float margin)
   {
       throw new NotImplementedException();
   }

   public void Draw(SKCanvas canvas, SKRect container)
   {
       throw new NotImplementedException();
   }

   public float GetLastY()
   {
       throw new NotImplementedException();
   }

   public float CalculateHeight(float width)
   {
       throw new NotImplementedException();
   }

   public float Render(SKCanvas canvas, float currentVerticalPosition, float margin)
   {
       var tempPosition = canvas.LocalClipBounds.Height - margin - CalculateHeight(canvas.LocalClipBounds.Width);
       Draw(canvas, tempPosition, margin);
       return currentVerticalPosition;
   }
}