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

        // Create a mock document and set the stream for testing
        var document = SKDocument.CreatePdf(stream);
        creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);

        var pdf = new PDF
        {
            documentCreator = creator,
            documentCloser = closer,
            stream = stream
        };

        // Act
        var resultByteArray = pdf
            .SetDocumentName("StreamTest")
            .AddPage(page => { }) // Add a mock page
            .SaveAsByteArray();

        // Convert the result byte array to an Image
        var resultImage = pdf.byteArrayToImage(resultByteArray);

        // Assert
        Assert.IsNotNull(resultImage, "Result Image should not be null");

        // Check if the result image is in JPEG format
        Assert.AreEqual(ImageFormat.Jpeg, resultImage.RawFormat, "Result Image should be in JPEG format");
        
    }
}