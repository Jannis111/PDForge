using System.IO;
using Aspose.Pdf.Devices;
using Avalonia.Media.Imaging;
using PDForgeAPI.Document.Pages;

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
}