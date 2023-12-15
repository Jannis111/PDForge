
using NSubstitute;
using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Document.Interfaces;
using SkiaSharp;

namespace PDForgeAPI.unittests.Overige_functionele_eisen
{
    public class OverigeFunctioneleEisen
    {
        PDF pdf;
        SKDocument document;

        [Test]
        [Author("Pascal")]
        [Description("Overige functionele eis: Een ontwikkelaar kan aangeven waar de gegenereerde PDF wordt opgeslagen")]
        public void WhenSaveToFilePathIsCalled_ThenSavePDFToFilePath()
        {
            //Arrange
            var customPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var customName = "CustomPathTest";

            var creator = Substitute.For<IDocumentCreator>();
            var closer = Substitute.For<IDocumentCloser>();

            document = SKDocument.CreatePdf(customName); //Set the custom name for the mock to test this later
            creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);

            pdf = new PDF();
            pdf.documentCreator = creator;
            pdf.documentCloser = closer;

            //Act
            pdf
                .SetDocumentName(customName)
                .AddPage(page => { })
                .SaveToFilePath(customPath);

            //Assert
            Assert.True(File.Exists(Path.Combine(customPath, customName + ".pdf")));

            //Clean up
            File.Delete(Path.Combine(customPath, customName + ".pdf"));
            document.Dispose();
        }

        [Test]
        [Author("Pascal")]
        [Description("Overige functionele eis alternatief scenario: Een ontwikkelaar kan aangeven waar de gegenereerde PDF wordt opgeslagen")]
        public void WhenSetFilePathIsCalledWithExistingFile_ThenReturnIOException()
        {
            //Arrange
            var customPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var customName = "CustomPathTest";

            var creator = Substitute.For<IDocumentCreator>();
            var closer = Substitute.For<IDocumentCloser>();

            document = SKDocument.CreatePdf(customName); //Set the custom name for the mock to test this later
            creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);

            pdf = new PDF();
            pdf.documentCreator = creator;
            pdf.documentCloser = closer;

            //Act
            pdf
                .SetDocumentName(customName)
                .AddPage(page => { })
                .SaveToFilePath(customPath);


            //Assert
            Assert.Throws<IOException>(() =>
                pdf
                .SetDocumentName(customName)
                .AddPage(page => { })
                .SaveToFilePath(customPath)
            );

            //Clean up
            File.Delete(Path.Combine(customPath, customName + ".pdf"));
            document.Dispose();
        }

        [Test]
        [Author("Pascal")]
        [Description("Overige functionele eis: Een ontwikkelaar kan aangeven waar de gegenereerde PDF wordt opgeslagen")]
        public void WhenSaveAsByteArrayIsCalled_ReturnArrayWithPDF()
        {
            //Arrange
            var creator = Substitute.For<IDocumentCreator>();
            var closer = Substitute.For<IDocumentCloser>();
            var stream = new MemoryStream();

            document = SKDocument.CreatePdf(stream); //Set the stream for the mock to test this later
            creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);

            pdf = new PDF();
            pdf.documentCreator = creator;
            pdf.documentCloser = closer;
            pdf.stream = stream;

            //Act
            var result = pdf
                .SetDocumentName("StreamTest")
                .AddPage(page => { })
                .SaveAsByteArray();

            //Assert
            Assert.NotNull(result);
            Assert.That(result.GetType(), Is.EqualTo(typeof(byte[])));

            //Clean up
            document.Dispose();
        }

    }
}