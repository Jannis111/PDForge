using FluentAssertions;
using NUnit.Framework;
using PDForge.Document;
using PDForge.Document.Page;
using SkiaSharp;

namespace PDForge.unittests.Usecase_Genereer_PDF
{
    public class PascalTests
    {

        private readonly string defaultname = "untitled";

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 2: De ontwikkelaar geeft de naam van het document aan")]
        public void WhenSetDocumentNameIsCalled_ThenReturnSKDocumentWithGivenName()
        {
            //Arrange
            var date = DateTime.Now;
            var name = "test";

            var expectedMeta = new SKDocumentPdfMetadata
            {
                Title = name,
                Creation = date
            };

            var expectedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name + ".pdf");
            var expectedResult = SKDocument.CreatePdf(expectedPath, expectedMeta);

            //Act
            PDF result = (PDF)PDForge
                .Create()
                .SetDocumentName(name);

            //Assert
            (result.document).Should().BeEquivalentTo(expectedResult);
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase alternative flow stap 2a: Ontwikkelaar geeft geen naam aan voor het bestand")]
        public void WhenSetDocumentNameIsNotCalled_ThenReturnSKDocumentWithDefaultName()
        {
            //Arrange
            var expectedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
            var expectedResult = SKDocument.CreatePdf(expectedPath);

            //Act
            var result = (PDF)PDForge
                .Create();

            //Assert
            (result.document).Should().BeEquivalentTo(expectedResult);
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 7: De ontwikkelaar geeft aan de pdf te willen genereren")]
        public void WhenGenerateIsCalledWithPage_ThenThrowNoException()
        {
            //Arrange
            Action<IPageBuilder> action = action => { };

            //Assert
            Assert.DoesNotThrow(() =>
            //Act
            PDForge
                .Create()
                .AddPage(action)
                .GeneratePDF()
            );
        }
    }
}
