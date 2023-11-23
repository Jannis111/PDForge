using FluentAssertions;
using NUnit.Framework;
using PDForgeAPI.API.Document;
using SkiaSharp;

namespace API.unittests.Usecase_Genereer_PDF
{
    public class GenereerPDF
    {

        [Test]
        [Author("Can, Jannis en Pascal")]
        [Description("Usecase stap 1: De ontwikkelaar geeft aan een PDF bestand te willen creeëren")]
        public void WhenCreateIsCalled_ThenReturnNewSKDocument()
        {
            //Act
            var result = ((PDF)PDForgeAPI.API.PDForge.Create()).document;

            //Assert
            (result).Should().BeOfType<SKDocument>();
        }


        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 2: De ontwikkelaar geeft de naam van het document aan")]
        public void WhenSetDocumentNameIsCalled_ThenReturnSKDocumentWithGivenName()
        {
            //Arrange
            var date = DateTime.Now;
            var name = "test" + (char)('A' + new Random().Next(26)) + new Random().NextDouble(); //random filename 

            var expectedMeta = new SKDocumentPdfMetadata
            {
                Title = name,
                Creation = date
            };

            var expectedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name + ".pdf");
            var expectedResult = SKDocument.CreatePdf(expectedPath, expectedMeta);

            //Assert
            Assert.Throws<IOException>(() =>
            {
                //Act
                var result = (PDF)PDForgeAPI.API.PDForge
                .Create()
                .SetDocumentName(name);
            });

            expectedResult.Dispose();
            File.Delete(expectedPath);
        }



        [Test]
        [Author("Pascal")]
        [Description("Usecase alternatief scenario stap 2a: Ontwikkelaar geeft geen naam aan voor het bestand")]
        public void WhenSetDocumentNameIsNotCalled_ThenReturnSKDocumentWithDefaultName()
        {
            //Arange
            var expectedPath = AppDomain.CurrentDomain.BaseDirectory;
            //Act
            var result = (PDF)PDForgeAPI.API.PDForge.Create();
            Assert.AreEqual(result.path, expectedPath);
        }

        [Test]
        [Author("Can")]
        [Description("Usecase stap 3: De ontwikkelaar geeft de afmeting van de pagina's aan")]
        public void WhenSetDimensionsIsCalled_ThenReturnSKDocumentWithGivenDimensions()
        {
            //Arrange
            var width = 500;
            var height = 100;

            //Act
            var result = (PDF)PDForgeAPI.API.PDForge.Create()
                                .SetDimensions(width, height, Unit.INCH);
            //Assert
            Assert.AreEqual(width * 72, result.width);
            Assert.AreEqual(height * 72, result.height);
        }

        [Test]
        [Author("Can")]
        [Description("Usecase alternatief scenario stap 3a : Geen afmetingen aangegeven")]
        public void WhenSetDimensionsIsNotCalled_ThenReturnSKDocumentWithDefaultDimensions()
        {
            //Arrange
            var defaultWitdh = 597.600037f;
            var defaultHeight = 842.399963f;

            //Act
            var result = (PDF)PDForgeAPI.API.PDForge.Create();

            //Assert
            Assert.AreEqual(defaultWitdh, result.width);
            Assert.AreEqual(defaultHeight, result.height);
        }

        [Test]
        [Author("Jannis Geerts")]
        [Description("Usecase stap 4: De ontwikkelaar geeft de marges van de pagina aan")]
        public void WhenSetMarginsIsCalled_ThenReturnSKDocumentWithGivenMargins()
        {
            //Arrange
            var margin = 1;
            var width = 10;
            var height = 20;
            var expectedRect = new SKRect(margin * 72, margin * 72, (width - margin) * 72, (height - margin) * 72);
            //Act
            var result = (PDF)PDForgeAPI.API.PDForge.Create()
                .SetDimensions(width, height, Unit.INCH)
                .SetMargins(margin, Unit.INCH);

            //assert
            (result.margin).Should().BeEquivalentTo(expectedRect);
        }

        [Test]
        [Author("Jannis Geerts")]
        [Description("Usecase alternatief scenario stap 4a: De ontwikkelaar geeft geen marges aan bij de pagina")]
        public void WhenSetMarginsIsNotCalled_ThenReturnSKDocumentWithDefaultMargins()
        {
            //arrange
            SKRect expectedSKRect = new(72, 72, (float)525.6, (float)770.4);

            //act
            PDF result = (PDF)PDForgeAPI.API.PDForge.Create();

            //assert
            (result.margin).Should().BeEquivalentTo(expectedSKRect);
        }

        [Test]
        [Author("Can")]
        [Description("Usecase stap 5: De ontwikkelaar geeft aan een nieuwe pagina toe te willen voegen aan het bestand")]
        public void WhenAddPageIsCalled_ThenReturnSKDocumentWithAddedPage()
        {
            //Assert
            Assert.DoesNotThrow(() =>
            //Act
            PDForgeAPI.API.PDForge.Create()
                .AddPage((Action) => { })
            );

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
            Assert.Throws<InvalidOperationException>(() =>
            //Act
            PDForgeAPI.API.PDForge.Create()
                       .SetDimensions(width, height, Unit.CM)
                       .SetMargins(5, Unit.CM)
                       .GeneratePDF());
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 7: De ontwikkelaar geeft aan de pdf te willen genereren")]
        public void WhenGenerateIsCalledWithPage_ThenThrowNoException()
        {
            //Assert
            Assert.DoesNotThrow(() =>
            //Act
            PDForgeAPI.API.PDForge
                .Create()
                .AddPage((page) => { })
                .GeneratePDF()
            );
        }

        [Test]
        [Author("Pascal")]
        [Description("Extra test: Filepath bestaat niet")]
        public void WhenWrongFilePathIsGiven_ThrowException()
        {
            //Assert
            var wrongPath = "WrongPathException";
            Assert.Throws<DirectoryNotFoundException>(() =>
            //Act
            PDForgeAPI.API.PDForge.Create()
            .SetFilePath(wrongPath)
            .AddPage((page) => { })
            .GeneratePDF()
            );
        }

        [Test]
        [Author("Pascal")]
        [Description("Extra test: Margin te groot")]
        public void WhenMarginIsTooBig_ThrowException()
        {
            //Assert
            var margin = 100;
            Assert.Throws<ArgumentException>(() =>
                       //Act
                       PDForgeAPI.API.PDForge.Create()
                       .SetMargins(margin, Unit.CM)
                       .AddPage((page) => { })
                       .GeneratePDF()
                       );
        }
    }
}
