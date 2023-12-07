using PDForgeAPI.Document.Exceptions.Image;
using SkiaSharp;

namespace PDForgeAPI.Utility;

public class ImageLoader
{
    private static readonly HashSet<string> SupportedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".jpeg", ".png", ".webp", ".jpg"
    };

    public static void AddSupportedExtension(string extension)
    {
        if (!extension.StartsWith("."))
        {
            extension = "." + extension;
        }
        SupportedExtensions.Add(extension.ToLowerInvariant());
    }
    public static SKImage LoadImageFromFilePath(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The specified image file was not found.", filePath);
        }

        string extension = Path.GetExtension(filePath).ToLowerInvariant();
        if (!SupportedExtensions.Contains(extension))
        {
            throw new UnsupportedImageFormatException($"Unsupported image format: {extension}");
        }

        using (var stream = File.OpenRead(filePath))
        {
            return SKImage.FromEncodedData(stream);
        }
    }
    
    public static SKImage LoadFromStream(Stream stream)
    {
        if (stream == null)
        {
            throw new ArgumentNullException(nameof(stream), "Stream is null.");
        }

        if (!stream.CanRead)
        {
            throw new ArgumentException("Stream is not readable.", nameof(stream));
        }

        try
        {
            var image = SKImage.FromEncodedData(stream);

            if (image == null)
            {
                throw new InvalidOperationException("Failed to load image from stream. The stream may contain invalid or unsupported data.");
            }

            return image;
        }
        catch (Exception ex)
        {
            throw new ReadStreamErrorException("An error occurred while reading from the stream.", ex);
        }
    }
    
    public static SKImage LoadFromByteArray(byte[] imageData)
    {
        if (imageData == null || imageData.Length == 0)
        {
            throw new ArgumentException("Image data is null or empty.");
        }

        try
        {
                var image = SKImage.FromEncodedData(imageData);
                if (image == null)
                {
                    throw new InvalidOperationException("Failed to create image from provided data. Data may be in an unsupported format or corrupted.");
                }

                return image;
            
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("An error occurred while loading the image.", ex);
        }
    
    }
}