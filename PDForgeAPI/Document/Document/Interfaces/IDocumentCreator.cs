using SkiaSharp;

namespace PDForgeAPI.Document.Document.Interfaces
{
    /// <summary>
    /// Provides a mechanism for creating a document.
    /// </summary>
    public interface IDocumentCreator
    {
        /// <summary>
        /// Creates a new document with the specified stream and PDF metadata.
        /// </summary>
        /// <param name="stream">The stream where the document will be written.</param>
        /// <param name="metadata">Metadata to be applied to the PDF document.</param>
        /// <returns>A new <see cref="SKDocument"/> instance.</returns>
        SKDocument CreateDocument(Stream stream, SKDocumentPdfMetadata metadata);
    }
}