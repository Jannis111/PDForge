using PDForgeAPI.Document.Pages.Elements.Interfaces;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber;

public class PageNumber : IPageNumberBuilder
{
    private int pageNr;
    internal String pageNumberText;
    
    public PageNumber(int pageNr)
    {
        this.pageNr = pageNr;
    }
    
   public IPageNumberBuilder AddPageNumberText(string text, Action <ITextBuilder> textConfiguration)
   {
       pageNumberText = new Text(textConfiguration);
       pageNumberText.SetAlignment(Alignment.Center);
       return this;
   }

   public void textConfiguration(PageNumberText)
   {
       
   }
   
}