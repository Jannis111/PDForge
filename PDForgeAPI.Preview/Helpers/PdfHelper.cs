using Aspose.Pdf.Devices;
using Avalonia.Media.Imaging;
using System;
using System.IO;

namespace PDForgeAPI.Preview.Helpers;

public class PdfHelper
{
    public static Bitmap RenderPdfToBitmap(Stream pdf)
    {
        Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(pdf);

        // Memory stream aanmaken
        using (MemoryStream imageStream = new MemoryStream())
        {
            // Only preview the first page
            var page = pdfDocument.Pages[1];

            Resolution resolution = new Resolution(300);
            PngDevice pngDevice = new PngDevice(500, 700, resolution);

            pngDevice.Process(page, imageStream);

            imageStream.Position = 0;

            // Return an Avalonia Bitmap of the stream
            return new Bitmap(imageStream);
        }
    }

    public static Bitmap MockRenderPdfToBitmap(Stream pdfStream)
    {
        // Path to a placeholder image
        var placeholderImagePath = "/Users/frejkeyser/Downloads/PDForge logo 2.png";

        // Check if the file exists
        if (!File.Exists(placeholderImagePath))
        {
            throw new FileNotFoundException($"Placeholder image not found at {placeholderImagePath}");
        }

        try
        {
            // Create and return a new Avalonia Bitmap from the placeholder image file
            return new Bitmap(placeholderImagePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating bitmap: {ex.Message}");
            // Return a null or a default Bitmap in case of an error
            return null;
        }
    }

}