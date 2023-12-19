using SkiaSharp;

namespace PDForgeAPI.Document.Document.Interfaces
{
    public interface IDocumentCreator
    {
        SKDocument CreateDocument(Stream stream, SKDocumentPdfMetadata metadata);
    }
}
