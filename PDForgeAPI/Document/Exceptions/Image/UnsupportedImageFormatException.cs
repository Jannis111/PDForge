namespace PDForgeAPI.Document.Exceptions.Image;

[Serializable]
public class UnsupportedImageFormatException : Exception
{
    public UnsupportedImageFormatException() { }

    public UnsupportedImageFormatException(string message)
        : base(message) { }

    public UnsupportedImageFormatException(string message, Exception inner)
        : base(message, inner) { }
}