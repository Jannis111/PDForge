using PDForgeAPI.Document.Document.Interfaces;
using SkiaSharp;

namespace PDForgeAPI.Document
{
    public class DocumentCloser : IDocumentCloser
    {
        public void CloseDocument(SKDocument document)
        {
            document.Close();
            document.Dispose();
        }
    }
}
