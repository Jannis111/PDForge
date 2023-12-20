using System;
using System.Drawing.Imaging;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Avalonia.Media.Imaging;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Preview.Helpers;

public class PdfHelper
{
    public static Bitmap RenderPdfToBitmap(string pdfFilePath)
    {
        Aspose.Pdf.Document pdfDocument = new Aspose.Pdf.Document(pdfFilePath);

        // Memory stream aanmaken
        using (MemoryStream imageStream = new MemoryStream())
        {
            // Pakt voor demo de eerste pagina uit het document
            var page = pdfDocument.Pages[1];

            Resolution resolution = new Resolution(300);
            PngDevice pngDevice = new PngDevice(500, 700, resolution);

            pngDevice.Process(page, imageStream);

            imageStream.Position = 0;

            // Return een Avalonia Bitmap van de stream
            return new Bitmap(imageStream);
        }
    }

    public static Bitmap? MockRenderPdfToBitmap()
        // {
        //     // Path to a placeholder image
        //     var placeholderImagePath = "/Users/frejkeyser/Downloads/PDForge logo 2.png";
        //
        //     // Check if the file exists
        //     if (!File.Exists(placeholderImagePath))
        //     {
        //         throw new FileNotFoundException($"Placeholder image not found at {placeholderImagePath}");
        //     }
        //
        //     try
        //     {
        //         // Create and return a new Avalonia Bitmap from the placeholder image file
        //         return new Bitmap(placeholderImagePath);
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine($"Error creating bitmap: {ex.Message}");
        //         // Return a null or a default Bitmap in case of an error
        //         return null;
        //     }
        // }
    {
        Console.WriteLine("MockRenderPdfToBitmap called");
        return null;
    }



}