using NUnit.Framework;
using PDForge;
using PDForge.Document.Page;
using PDForge.Document;
using SkiaSharp;
using FluentAssertions;

namespace PDForge.unittests.Usecase_Genereer_PDF
{
    public class GenereerPDF
    {
        private readonly string defaultname = "untitled";

        [Test]
        [Author("Can, Jannis en Pascal")]
        [Description("Usecase stap 1: De ontwikkelaar geeft aan een PDF bestand te willen creeëren")]
        public void WhenCreateIsCalled_ThenReturnNewSKDocument()
        {
            //Arrange
            var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");

            var expectedResult = SKDocument.CreatePdf(defaultPath);

            //Act
            var result = ((PDF)PDForge.Create()).document;

            //Assert
            (result).Should().BeEquivalentTo(expectedResult);
        }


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
        [Description("Usecase alternatief scenario stap 2a: Ontwikkelaar geeft geen naam aan voor het bestand")]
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
        [Author("Can")]
        [Description("Usecase stap 3: De ontwikkelaar geeft de afmeting van de pagina's aan")]
        public void WhenSetDimensionsIsCalled_ThenReturnSKDocumentWithGivenDimensions()
        {
            //Arrange
            var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
            var width = 500 * 72;
            var height = 100 * 72;
            var expectedResult = SKDocument.CreatePdf(defaultPath)
                .BeginPage(width, height);

            //Act
            var result = (PDF)PDForge.Create()
                                .SetDimensions(width, height, Unit.INCH);
            //Assert
            (result.document).Should().BeEquivalentTo(expectedResult);

        }

        [Test]
        [Author("Can")]
        [Description("Usecase alternatief scenario stap 3a : Geen afmetingen aangegeven")]
        public void WhenSetDimensionsIsNotCalled_ThenReturnSKDocumentWithDefaultDimensions()
        {
            //Arrange
            var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
            var defaultWitdh = 595.44;
            var defaultHeight = 941.68;
            var expectedResult = SKDocument.CreatePdf(defaultPath)
                                            .BeginPage((float)defaultWitdh, (float)defaultHeight);

            //Act
            var result = (PDF)PDForge.Create();

            //Assert
            (result.document).Should().BeEquivalentTo(expectedResult);

        }

        [Test]
        [Author("Jannis Geerts")]
        [Description("Usecase stap 4: De ontwikkelaar geeft de marges van de pagina aan")]
        public void WhenSetMarginsIsCalled_ThenReturnSKDocumentWithGivenMargins()
        {
            //arrange
            PDF document = new PDF();

            //act
            var expectedResult = document.SetMargins(10, Unit.CM);
            var result = (PDF)PDForge.Create().SetMargins(10, Unit.CM);

            //assert
            (result.document).Should().BeEquivalentTo(expectedResult);
        }

        [Test]
        [Author("Jannis Geerts")]
        [Description("Usecase alternatief scenario stap 4a: De ontwikkelaar geeft geen marges aan bij de pagina")]
        public void WhenSetMarginsIsNotCalled_ThenReturnSKDocumentWithDefaultMargins()
        {
            //arrange
            SKRect expectedSKRect = new SKRect(72, 72, (float)523.44, (float)523.44);

            //act
            PDF result = (PDF)PDForge.Create();

            //assert
            (result.margin).Should().BeEquivalentTo(expectedSKRect);
        }

        [Test]
        [Author("Can")]
        [Description("Usecase stap 5: De ontwikkelaar geeft aan een nieuwe pagina toe te willen voegen aan het bestand")]
        public void WhenAddPageIsCalled_ThenReturnSKDocumentWithAddedPage()
        {
            //Arrange
            var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
            var width = 500;
            var height = 100;
            SKDocument expectedResult = SKDocument.CreatePdf(defaultPath);
            expectedResult.BeginPage(width * 72, height * 72);
            expectedResult.EndPage();                     

            //Act
            var result = (PDF)PDForge.Create()
                .SetDimensions(width, height, Unit.INCH)
                .AddPage((Action) => { });

            //Assert
            (result.document).Should().BeEquivalentTo(expectedResult);
        }

        [Test]
        [Author("Can")]
        [Description("Usecase alternatief scenario stap 5a: Geen pagina's aangegeven")]
        public void WhenGenerateIsCalledWithoutPage_ThenThrowException()
        {
            //Arrange
            var width = 500;
            var height = 100;

            //Assert
            Assert.Throws<Exception>(() => 
            //Act
            PDForge.Create()
                       .SetDimensions(width, height, Unit.CM)
                       .SetMargins(5, Unit.CM)
                       .GeneratePDF());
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
