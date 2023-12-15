namespace PDForgeAPI.Document.Exceptions.Image;

[Serializable]
public class ReadStreamErrorException : Exception
{
    

    public ReadStreamErrorException(string message, Exception inner)
        : base(message, inner) { }
}