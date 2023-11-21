using PDForge;
using PDForge.Document;
using PDForge.Document.Page;
using PDForge.Elements;
using SkiaSharp;
using System;

namespace Program
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // ... Do something with the document
            {
                PDForge.PDForge2.Create()
                    .SetDocumentName("Test")
                    .SetDimensions(20, 40, Unit.INCH)
                    .SetMargins(2, Unit.INCH)
                    .AddPage(action =>
                    {
                        // Assuming AddText is a method on IPageBuilder and pageBuilder is an instance of IPageBuilder
                        action.AddText("Hello World", textBuilder =>
                        {
                            textBuilder.SetFont("Arial")
                                       .SetTextSize(12)
                                       .SetTextColor(Colors.Black) // Assuming Black is a valid predefined color
                                       .SetBold()
                                       .SetItalics()
                                       .SetUnderline()
                                       .SetStrikethrough();
                            
                        });
                        action.DrawText()

                        // ... Add more text or other elements
                    })
                     
                    .GeneratePDF(); // Assuming GeneratePDF returns the document
                                    // ... Do something with the document
            }
        }
    }
}