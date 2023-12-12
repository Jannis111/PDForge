namespace PDForgeAPI.Document.Exceptions.Image;

[Serializable]
public class InvalidImageDataException : Exception
{
    

    public InvalidImageDataException(string message, Exception inner)
        : base(message, inner) { }
}