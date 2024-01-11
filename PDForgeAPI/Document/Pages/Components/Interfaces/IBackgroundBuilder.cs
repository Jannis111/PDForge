using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Components.Interfaces
{
    /// <summary>
    /// Provides an interface for configuring the background of a page component.
    /// Allows setting a background image or a background color.
    /// </summary>
    public interface IBackgroundBuilder
    {
        /// <summary>
        /// Sets a background image for the component.
        /// </summary>
        /// <param name="image">The <see cref="SKImage"/> to be used as the background image.</param>
        void SetBackgroundImage(SKImage image);

        /// <summary>
        /// Sets a background image for the component with a specified opacity.
        /// </summary>
        /// <param name="image">The <see cref="SKImage"/> to be used as the background image.</param>
        /// <param name="opacity">The opacity level of the background image (0 to 1 range).</param>
        void SetBackgroundImage(SKImage image, double opacity);

        /// <summary>
        /// Sets the background color for the component.
        /// </summary>
        /// <param name="hexCodeColor">The hex code of the color to be used as the background (e.g., "#FF0000" for red).</param>
        void SetBackgroundColor(string hexCodeColor);
    }
}