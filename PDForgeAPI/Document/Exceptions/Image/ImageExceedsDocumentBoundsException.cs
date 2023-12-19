namespace PDForgeAPI.Document.Exceptions.Image;

public class ImageExceedsDocumentBoundsException : Exception
{

    public ImageExceedsDocumentBoundsException(string message)
        : base(message) { }

}