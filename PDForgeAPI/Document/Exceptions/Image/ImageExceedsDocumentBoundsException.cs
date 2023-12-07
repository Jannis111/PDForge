namespace PDForgeAPI.Document.Exceptions.Image;

public class ImageExceedsDocumentBoundsException : Exception
{
    public ImageExceedsDocumentBoundsException() { }

    public ImageExceedsDocumentBoundsException(string message)
        : base(message) { }

    public ImageExceedsDocumentBoundsException(string message, Exception inner)
        : base(message, inner) { }
}