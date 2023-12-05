namespace PDForgeAPI.Document.Exceptions.Image;

[Serializable]
public class ReadStreamErrorException : Exception
{
    public ReadStreamErrorException() { }

    public ReadStreamErrorException(string message)
        : base(message) { }

    public ReadStreamErrorException(string message, Exception inner)
        : base(message, inner) { }
}