using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Document.Interfaces
{
    /// <summary>
    /// Provides a builder interface for creating and configuring a PDF document.
    /// Allows adding pages, setting dimensions, margins, headers, footers, and background elements.
    /// </summary>
    public interface IPDFBuilderBase
    {
        /// <summary>
        /// Adds a new page to the PDF document with custom configurations.
        /// </summary>
        /// <example>
        /// <code>
        /// pdfBuilder.AddPage(page => {
        ///     // Configure the page here
        /// });
        /// </code>
        /// </example>
        /// <param name="action">An action that configures the page using the <see cref="IPageBuilder"/> interface.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase AddPage(Action<IPageBuilder> action);

        /// <summary>
        /// Sets the dimensions for the PDF document.
        /// </summary>
        /// <example>
        /// <code>
        /// pdfBuilder.SetDimensions(21, 29.7, Unit.CM);
        /// </code>
        /// </example>
        /// <param name="width">The width of the document.</param>
        /// <param name="height">The height of the document.</param>
        /// <param name="unit">The unit of measurement for the dimensions (CM or INCH).</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetDimensions(float width, float height, Unit unit);

        /// <summary>
        /// Sets the margins for the entire PDF document.
        /// </summary>
        /// <example>
        /// <code>
        /// pdfBuilder.SetMargins(2, Unit.CM);
        /// </code>
        /// </example>
        /// <param name="margin">The size of the margin.</param>
        /// <param name="unit">The unit of measurement for the margin (CM or INCH).</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetMargins(float margin, Unit unit);
        
        /// <summary>
        /// Sets a default header for all pages in the PDF document.
        /// </summary>
        /// <example>
        /// <code>
        /// pdfBuilder.SetDefaultHeader(header => {
        ///     header.AddText("Header Text", text => text.SetFont("Arial"));
        /// });
        /// </code>
        /// </example>
        /// <param name="headerAction">An action that configures the header using the chainable methods in the <see cref="IHeaderBuilder"/> interface.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetDefaultHeader(Action<IHeaderBuilder> headerAction);

        /// <summary>
        /// Sets a default footer for all pages in the PDF document.
        /// </summary>
        /// <example>
        /// <code>
        /// pdfBuilder.SetDefaultFooter(footer => {
        ///     footer.AddText("Footer Text", text => text.SetFont("Arial"));
        /// });
        /// </code>
        /// </example>
        /// <param name="footerAction">An action that configures the footer using the chainable methods in the <see cref="IFooterBuilder"/> interface.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetDefaultFooter(Action<IFooterBuilder> footerAction);

        /// <summary>
        /// Sets a background image for the PDF document from a file path.
        /// </summary>
        /// <example>
        /// <code>
        /// pdfBuilder.SetBackgroundImage("path/to/image.jpg");
        /// </code>
        /// </example>
        /// <param name="imagePath">The file path of the image to be set as background.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetBackgroundImage(string imagePath);
        
        /// <summary>
        /// Sets a background image for the PDF document from a stream.
        /// </summary>
        /// <param name="imageStream">The stream containing the image to be set as background.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetBackgroundImage(Stream imageStream);

        /// <summary>
        /// Sets a background image for the PDF document from a byte array.
        /// </summary>
        /// <param name="imageByteArray">The byte array of the image to be set as background.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetBackgroundImage(byte[] imageByteArray);

        /// <summary>
        /// Sets a background image with specified opacity for the PDF document from a file path.
        /// </summary>
        /// <param name="imagePath">The file path of the image to be set as background.</param>
        /// <param name="opacity">The opacity level of the background image.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetBackgroundImage(string imagePath, double opacity);

        /// <summary>
        /// Sets a background image with specified opacity for the PDF document from a stream.
        /// </summary>
        /// <param name="imageStream">The stream containing the image to be set as background.</param>
        /// <param name="opacity">The opacity level of the background image.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetBackgroundImage(Stream imageStream, double opacity);

        /// <summary>
        /// Sets a background image with specified opacity for the PDF document from a byte array.
        /// </summary>
        /// <param name="imageByteArray">The byte array of the image to be set as background.</param>
        /// <param name="opacity">The opacity level of the background image.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetBackgroundImage(byte[] imageByteArray, double opacity);
        
        /// <summary>
        /// Sets the background color for the PDF document.
        /// </summary>
        /// <example>
        /// <code>
        /// pdfBuilder.SetBackgroundColor(Colors.Black);
        /// </code>
        /// </example>
        /// <param name="hexCodeColor">The hex code of the color to be used as the background.</param>
        /// <returns>An instance of <see cref="IPDFBuilderBase"/> for method chaining.</returns>
        IPDFBuilderBase SetBackgroundColor(string hexCodeColor);

        /// <summary>
        /// Saves the constructed PDF document to a specified file path.
        /// </summary>
        /// <example>
        /// <code>
        /// pdfBuilder.SaveToFilePath("path/to/document.pdf");
        /// </code>
        /// </example>
        /// <param name="filePath">The file path where the PDF should be saved.</param>
        void SaveToFilePath(string filePath);

        /// <summary>
        /// Saves the constructed PDF document to a provided stream.
        /// </summary>
        /// <example>
        /// <code>
        /// using var stream = new MemoryStream();
        /// pdfBuilder.SaveToStream(stream);
        /// </code>
        /// </example>
        /// <param name="destinationStream">The stream where the PDF should be saved.</param>
        void SaveToStream(Stream destinationStream);

        /// <summary>
        /// Saves the constructed PDF document as a stream and returns it.
        /// </summary>
        /// <example>
        /// <code>
        /// Stream pdfStream = pdfBuilder.SaveAsStream();
        /// // Use the stream as needed
        /// </code>
        /// </example>
        /// <returns>A <see cref="Stream"/> containing the PDF document.</returns>
        Stream SaveAsStream();

        /// <summary>
        /// Saves the constructed PDF document as a byte array and returns it.
        /// </summary>
        /// <example>
        /// <code>
        /// byte[] pdfBytes = pdfBuilder.SaveAsByteArray();
        /// // Use the byte array as needed
        /// </code>
        /// </example>
        /// <returns>A byte array containing the PDF document.</returns>
        byte[] SaveAsByteArray();

        void Preview();
    }
}
