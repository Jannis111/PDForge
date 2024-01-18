using Aspose.Pdf.Devices;
using Avalonia.Media.Imaging;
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
}