using PDForgeAPI.Utility;

namespace PDForgeAPI.Document.Pages.Elements.Interfaces
{
    /// <summary>
    /// Provides a builder interface for configuring text elements in a document.
    /// Allows setting of font properties, styling, and alignment.
    /// </summary>
    public interface ITextBuilder
    {
        /// <summary>
        /// Sets the font for the text.
        /// Font can be set using the fonts defined in the static <see cref="Fonts"/> class.
        /// </summary>
        /// <example>
        /// <code>
        /// text.SetFont(Fonts.Arial);
        /// </code>
        /// </example>
        /// <param name="font">The font name to be applied to the text.</param>
        /// <returns>An instance of <see cref="ITextBuilder"/> for method chaining.</returns>
        ITextBuilder SetFont(string font);

        /// <summary>
        /// Sets the size of the text.
        /// </summary>
        /// <example>
        /// <code>
        /// text.SetTextSize(12);
        /// </code>
        /// </example>
        /// <param name="size">The text size in points.</param>
        /// <returns>An instance of <see cref="ITextBuilder"/> for method chaining.</returns>
        ITextBuilder SetTextSize(int size);

        /// <summary>
        /// Sets the color of the text.
        /// </summary>
        /// <example>
        /// <code>
        /// text.SetTextColor("#FF0000"); // Red color
        /// </code>
        /// </example>
        /// <param name="color">The color code (e.g., "#FF0000" for red) to be applied to the text.</param>
        /// <returns>An instance of <see cref="ITextBuilder"/> for method chaining.</returns>
        ITextBuilder SetTextColor(string color);

        /// <summary>
        /// Applies bold formatting to the text.
        /// </summary>
        /// <example>
        /// <code>
        /// text.SetBold();
        /// </code>
        /// </example>
        /// <returns>An instance of <see cref="ITextBuilder"/> for method chaining.</returns>
        ITextBuilder SetBold();

        /// <summary>
        /// Applies underline formatting to the text.
        /// </summary>
        /// <example>
        /// <code>
        /// text.SetUnderline();
        /// </code>
        /// </example>
        /// <returns>An instance of <see cref="ITextBuilder"/> for method chaining.</returns>
        ITextBuilder SetUnderline();

        /// <summary>
        /// Applies strikethrough formatting to the text.
        /// </summary>
        /// <example>
        /// <code>
        /// text.SetStrikethrough();
        /// </code>
        /// </example>
        /// <returns>An instance of <see cref="ITextBuilder"/> for method chaining.</returns>
        ITextBuilder SetStrikethrough();

        /// <summary>
        /// Applies italic formatting to the text.
        /// </summary>
        /// <example>
        /// <code>
        /// text.SetItalics();
        /// </code>
        /// </example>
        /// <returns>An instance of <see cref="ITextBuilder"/> for method chaining.</returns>
        ITextBuilder SetItalics();

        /// <summary>
        /// Sets the alignment of the text.
        /// Alignment can be set using the enums defined in <see cref="Alignment"/>.
        /// </summary>
        /// <example>
        /// <code>
        /// text.SetAlignment(Alignment.Left);
        /// </code>
        /// </example>
        /// <param name="alignment">The desired alignment (e.g., left, right, center) for the text.</param>
        /// <returns>An instance of <see cref="ITextBuilder"/> for method chaining.</returns>
        ITextBuilder SetAlignment(Alignment alignment);
    }
}
