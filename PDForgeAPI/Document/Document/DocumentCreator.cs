using PDForgeAPI.Document.Document.Interfaces;
using SkiaSharp;

namespace PDForgeAPI.Document.Document
{
    internal class DocumentCreator : IDocumentCreator
    {
        public SKDocument CreateDocument(Stream stream, SKDocumentPdfMetadata metadata)
        {
            return SKDocument.CreatePdf(stream, metadata);
        }
    }
}
