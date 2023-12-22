using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.Table;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Components.Interfaces;

public class ElementContainer
{
    internal List<Element> elements = new();
    internal List<Element> overFlowElements = new();

    public ElementContainer AddText(string text, Action<ITextBuilder> action)
    {
        var textBuilder = new Text(text);
        action(textBuilder);
        elements.Add(textBuilder);
        return this;
    }

    public ElementContainer AddImage(SKImage image, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(image);
        imageConfiguration(newImage);
        elements.Add(newImage);
        return this;
    }

    public ElementContainer AddImage(string filePath, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(filePath);
        imageConfiguration(newImage);
        elements.Add(newImage);
        return this;
    }
    public ElementContainer AddImage(byte[] image, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(image);
        imageConfiguration(newImage);
        elements.Add(newImage);
        return this;
    }

    public ElementContainer AddImage(FileStream imageStream, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(imageStream);
        imageConfiguration(newImage);
        elements.Add(newImage);
        return this;
    }

    public ElementContainer AddTable(Action<ITableBuilder> tableChain)
    {
        var tableBuilder = new Table();
        tableChain(tableBuilder);
        if (tableBuilder.rows.Count == 0)
        {
            throw new ArgumentException("Table must have at least one row");
        }

        elements.Add(tableBuilder);
        return this;
    }

    public virtual float Render(SKCanvas canvas, float currentVerticalPosition, float margin)
    {
        foreach (var element in elements)
        {
            // Check for overflow while drawing elements
            if (element.CalculateHeight(canvas.LocalClipBounds.Width - margin * 2) + currentVerticalPosition
                > canvas.LocalClipBounds.Height - margin)
            {
                // Save the overflown elements for later use (to render to a new page)
                overFlowElements = elements.SkipWhile(e => e != element).ToList();
                return currentVerticalPosition;
            }
            currentVerticalPosition = element.Render(canvas, currentVerticalPosition, margin);
        }

        return currentVerticalPosition;
    }
}

