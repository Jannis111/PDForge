using SkiaSharp;

namespace PDForgeAPI.Document.Interfaces
{
    public interface IDocumentCreator
    {
        SKDocument CreateDocument(Stream stream, SKDocumentPdfMetadata metadata);
    }
}
