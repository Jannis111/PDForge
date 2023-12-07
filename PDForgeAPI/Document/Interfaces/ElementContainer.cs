using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Utility;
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

    public ElementContainer AddImage(SKImage image, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(image);
        imageConfiguration(newImage);
        Elements.Add(newImage);
        return this;
    }

    public ElementContainer AddImage(string filePath, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(filePath);
        imageConfiguration(newImage);
        Elements.Add(newImage);
        return this;
    }
    public ElementContainer AddImage(byte[] image, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(image);
        imageConfiguration(newImage);
        Elements.Add(newImage);
        return this;
    }

    public ElementContainer AddImage(FileStream imageStream, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(imageStream);
        imageConfiguration(newImage);
        Elements.Add(newImage);
        return this;
    }

    public ElementContainer AddTable(Action<ITableBuilder> tableChain){
        throw new NotImplementedException();
    }
}