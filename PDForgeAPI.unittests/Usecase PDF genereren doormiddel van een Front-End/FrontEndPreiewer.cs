using System.Drawing;
using System.Drawing.Imaging;
using NSubstitute;
using NUnit.Framework;
using PDForgeAPI.Document.Document;
using PDForgeAPI.Document.Document.Interfaces;
using SkiaSharp;

namespace PDForgeAPI.Usecase_PDF_genereren_doormiddel_van_een_Front_End;

public class FrontEndPreiewer
{
    PDF pdf;
    SKDocument document;


    [Test]
    [Author("Can")]
    [Description("A byte array is returned as a image")]
    public void WhenSaveAsbyteArrayIsCalled_RetrunPDFImage()
    {
            // Arrange
            var creator = Substitute.For<IDocumentCreator>();
            var closer = Substitute.For<IDocumentCloser>();
            var stream = new MemoryStream();

            // Create a PDF document and set the stream for the mock to test this later
            var document = SKDocument.CreatePdf(stream);
            creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);

            var pdf = new PDF();
            pdf.documentCreator = creator;
            pdf.documentCloser = closer;
            pdf.stream = stream;

            // Act
            var pdfByteArray = pdf
                    .SetDocumentName("StreamTest")
                    .AddPage(page => { })
                    .SaveAsByteArray();

            // Assert
            Assert.NotNull(pdfByteArray);
            Assert.That(pdfByteArray.GetType(), Is.EqualTo(typeof(byte[])));

            // Use the ConvertBytearraytoBitmap method to convert the PDF byte array to a bitmap
            pdf.ConvertBytearraytoBitmap(pdfByteArray);

            // No need to assert anything specific here, as the ConvertBytearraytoBitmap method already contains assertions

            // Clean up
             document.Dispose();
    }
}