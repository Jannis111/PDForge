namespace PDForgeAPI.Document.Exceptions.Image;

[Serializable]
public class UnsupportedImageFormatException : Exception
{
   
    public UnsupportedImageFormatException(string message)
        : base(message) { }

}