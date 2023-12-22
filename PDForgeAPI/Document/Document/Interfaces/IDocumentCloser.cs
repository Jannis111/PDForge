using SkiaSharp;

namespace PDForgeAPI.Document.Document.Interfaces
{
    /// <summary>
    /// Provides a mechanism for closing the document.
    /// </summary>
    public interface IDocumentCloser
    {
        /// <summary>
        /// Closes the specified document.
        /// </summary>
        /// <param name="document">The <see cref="SKDocument"/> to be closed.</param>
        void CloseDocument(SKDocument document);
    }
}