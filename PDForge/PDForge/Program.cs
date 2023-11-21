using PDForge.Document;
using PDForge.Elements;
using SkiaSharp;

namespace PDForge
{
    public class Program
    {
        public static void main(string[] args)
        {
            var pdfBuilder = PDForge2.Create()
                .SetDocumentName("Test")
                .SetDimensions(20, 40, Unit.INCH)
                .SetMargins(20, Unit.INCH);

            pdfBuilder.AddPage(pageBuilder =>
            {
                // Assuming AddText is a method on IPageBuilder and pageBuilder is an instance of IPageBuilder
                pageBuilder.AddText("Hello World", textBuilder =>
                {
                    textBuilder.SetFont("Arial")
                               .SetTextSize(12)
                               .SetTextColor(Colors.Black) // Assuming Black is a valid predefined color
                               .SetBold()
                               .SetItalics()
                               .SetUnderline()
                               .SetStrikethrough();
                });

                // ... Add more text or other elements
            });

            pdfBuilder.GeneratePDF(); // Assuming GeneratePDF returns the document
            // ... Do something with the document
        }
    }
}
