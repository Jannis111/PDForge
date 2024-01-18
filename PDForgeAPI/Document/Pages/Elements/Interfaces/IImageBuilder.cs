using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces
{
    /// <summary>
    /// Provides methods to build and configure image elements within a document.
    /// </summary>
    public interface IImageBuilder
    {
        /// <summary>
        /// Sets the DPI (dots per inch) for the image.
        /// </summary>
        /// <param name="dpi">The DPI value to set for the image.</param>
        /// <returns>An instance of <see cref="IImageBuilder"/> for method chaining.</returns>
        IImageBuilder SetDpi(int dpi);

        /// <summary>
        /// Sets the position of the image within the document.
        /// </summary>
        /// <param name="x">The x-coordinate of the image's position.</param>
        /// <param name="y">The y-coordinate of the image's position.</param>
        /// <returns>An instance of <see cref="IImageBuilder"/> for method chaining.</returns>
        IImageBuilder SetPosition(float x, float y);

        /// <summary>
        /// Sets the alignment of the image within its container.
        /// </summary>
        /// <param name="alignment">The alignment for the image (e.g., left, right, center).</param>
        /// <returns>An instance of <see cref="IImageBuilder"/> for method chaining.</returns>
        IImageBuilder SetAlignment(Alignment alignment);

        /// <summary>
        /// Sets the dimensions of the image, allowing for scaling.
        /// </summary>
        /// <param name="x1">The starting x-coordinate for the image.</param>
        /// <param name="y1">The starting y-coordinate for the image.</param>
        /// <param name="x2">The ending x-coordinate for the image's width.</param>
        /// <returns>An instance of <see cref="IImageBuilder"/> for method chaining.</returns>
        IImageBuilder SetDimensions(int x1, int y1, int x2);

        /// <summary>
        /// Sets the absolute dimensions of the image.
        /// </summary>
        /// <param name="x1">The starting x-coordinate for the image.</param>
        /// <param name="y1">The starting y-coordinate for the image.</param>
        /// <param name="x2">The ending x-coordinate for the image's width.</param>
        /// <param name="y2">The ending y-coordinate for the image's height.</param>
        /// <returns>An instance of <see cref="IImageBuilder"/> for method chaining.</returns>
        IImageBuilder SetAbsoluteDimensions(int x1, int y1, int x2, int y2);
    }
}
