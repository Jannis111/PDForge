using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.Document.Interfaces;

public class ElementContainer
{
    public List<Element> Elements = new List<Element>();
    public ElementContainer AddText(string text, Action<ITextBuilder> action)
    {
        var newText = new Text(text);
        action(newText);
        Elements.Add(newText);
        return this;
    }

    public ElementContainer AddImage(SKImage image, Action<IImageBuilder> configureText)
    {
        throw new NotImplementedException();
    }
    public ElementContainer AddImage(byte[] image, Action<IImageBuilder> configureText){
        throw new NotImplementedException();
    }
    public ElementContainer AddImage(FileStream image, Action<IImageBuilder> configureText){
        throw new NotImplementedException();
    }
    public ElementContainer AddTable(Action<ITableBuilder> tableChain){
        throw new NotImplementedException();
    }
    
}

