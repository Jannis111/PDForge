using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Document.Pages.Elements.Table;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Components.Interfaces;

/// <summary>
/// Represents a container for various elements in a document.
/// This class provides methods to add text, images, and tables to a document.
/// An <c>ElementContainer </c> is inherited by <c>header</c>, <c>body </c>and <c>footer</c>.
/// </summary>
public class ElementContainer
{
    internal List<Element> elements = new();
    internal List<Element> overFlowElements = new();

    /// <summary>
    /// Adds text to the document using a specified styling action.
    /// </summary>
    /// <example>
    /// <code>
    /// elementContainer.AddText("Hello World", textBuilder =>
    /// {
    ///     textBuilder.SetFont("Arial").SetTextSize(12).SetTextColor(Colors.Black);
    /// });
    /// </code>
    /// </example>
    /// <param name="text">The text to add to the document.</param>
    /// <param name="action">An action to configure the text styling.</param>
    /// <returns>The <see cref="ElementContainer"/> instance for chaining.</returns>
    
    public ElementContainer AddText(string text, Action<ITextBuilder> action)
    {
        var textBuilder = new Text(text);
        action(textBuilder);
        elements.Add(textBuilder);
        return this;
    }
    
    /// <summary>
    /// Adds an image to the document from an <see cref="SKImage"/> object with a configuration action.
    /// </summary>
    /// <example>
    /// <code>
    /// elementContainer.AddImage(skImage, imageBuilder =>
    /// {
    ///     imageBuilder.SetWidth(200).SetHeight(100);
    /// });
    /// </code>
    /// </example>
    /// <param name="image">The <see cref="SKImage"/> object to add to the document.</param>
    /// <param name="imageConfiguration">The lambda expression containing method chains from <see cref="Image"/> to configure the image element.</param>
    /// <returns>The <see cref="ElementContainer"/> instance for chaining.</returns>

    public ElementContainer AddImage(SKImage image, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(image);
        imageConfiguration(newImage);
        elements.Add(newImage);
        return this;
    }
    
    /// <summary>
    /// Adds an image to the document from a string containing a filepath to an image with a configuration action.
    /// </summary>
    /// <example>
    /// <code>
    /// elementContainer.AddImage("file/to/image.jpg", imageBuilder =>
    /// {
    ///     imageBuilder.SetWidth(200).SetHeight(100);
    /// });
    /// </code>
    /// </example>
    /// <param name="filePath">The filepath to the image to add to the document.</param>
    /// <param name="imageConfiguration">The lambda expression containing method chains from <see cref="Image"/> to configure the image element.</param>
    /// <returns>The <see cref="ElementContainer"/> instance for chaining.</returns>

    public ElementContainer AddImage(string filePath, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(filePath);
        imageConfiguration(newImage);
        elements.Add(newImage);
        return this;
    }
    
    /// <summary>
    /// Adds an image to the document from a byte array containing an image with a configuration action.
    /// </summary>
    /// <example>
    /// <code>
    /// byte[] imageData = File.ReadAllBytes("path/to/image.jpg");
    /// elementContainer.AddImage(imageData, imageBuilder =>
    /// {
    ///     imageBuilder.SetWidth(200).SetHeight(100);
    /// });
    /// </code>
    /// </example>
    /// <param name="image">The byte array containing the image to add to the document.</param>
    /// <param name="imageConfiguration">The lambda expression containing method chains from <see cref="Image"/> to configure the image element.</param>
    /// <returns>The <see cref="ElementContainer"/> instance for chaining.</returns>
    public ElementContainer AddImage(byte[] image, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(image);
        imageConfiguration(newImage);
        elements.Add(newImage);
        return this;
    }
    
    /// <summary>
    /// Adds an image to the document from a FileStream containing an image with a configuration action.
    /// </summary>
    /// <example>
    /// <code>
    /// using (var imageStream = new FileStream("path/to/image.jpg", FileMode.Open))
    /// {
    ///     elementContainer.AddImage(imageStream, imageBuilder =>
    ///     {
    ///         imageBuilder.SetWidth(200).SetHeight(100);
    ///     });
    /// }
    /// </code>
    /// </example>
    /// <param name="imageStream">The FileStream containing the image to add to the document.</param>
    /// <param name="imageConfiguration">The lambda expression containing method chains from <see cref="Image"/> to configure the image element.</param>
    /// <returns>The <see cref="ElementContainer"/> instance for chaining.</returns>

    public ElementContainer AddImage(FileStream imageStream, Action<IImageBuilder> imageConfiguration)
    {
        var newImage = new Image(imageStream);
        imageConfiguration(newImage);
        elements.Add(newImage);
        return this;
    }

    /// <summary>
    /// Adds a table to the document with configuration through the <see cref="ITableBuilder"/> interface.
    /// The table is composed of rows and columns, each of which can be individually configured.
    /// This method enforces the creation of at least one row in the table.
    /// An exception is thrown if the table is configured with no rows or if the table's size exceeds the page dimensions.
    /// param name="tableChain"&gt;An action that defines the configuration of the table. 
    /// This action provides access to the <see cref="ITableBuilder"/> interface, which is used to add rows and set properties like border line width and table line color.&lt;/param&gt;
    /// </summary>
    /// <example>
    /// <code>
    /// var elementContainer = new ElementContainer();
    /// elementContainer.AddTable(tableBuilder =>
    /// {
    ///  tableBuilder.SetBorderLineWidth(1)
    ///     .SetTableLineColor(Colors.Black)
    ///     .Row(row =>
    ///     {
    ///         row.Column(column => column.AddText("Column 1", textStyling => { }));
    ///         row.Column(column => column.AddText("Column 2", textStyling => { }));
    ///     });
    ///});
    /// });
    /// </code>
    /// </example>
    /// <param name="tableChain">An action that defines the configuration of the table.</param>
    /// <returns>The <see cref="ElementContainer"/> instance for method chaining.</returns>
    /// <exception cref="ArgumentException">Thrown when no rows are added to the table.</exception>
    /// <exception cref="IOException">Thrown when the table's size exceeds the allowable page dimensions.</exception>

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

