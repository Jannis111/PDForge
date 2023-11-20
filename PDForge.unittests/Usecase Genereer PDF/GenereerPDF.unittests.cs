using NUnit.Framework;
using PDForge;
using PDForge.Document.Page;
using PDForge.Document;
using SkiaSharp;
using FluentAssertions;
using System.Security.Cryptography;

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
            //Act
            var result = ((PDF)PDForge.Create()).document;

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
                var result = (PDF)PDForge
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
            var result = (PDF)PDForge.Create();
            Assert.AreEqual(result.path,  expectedPath);
        }

        [Test]
        [Author("Can")]
        [Description("Usecase stap 3: De ontwikkelaar geeft de afmeting van de pagina's aan")]
        public void WhenSetDimensionsIsCalled_ThenReturnSKDocumentWithGivenDimensions()
        {
            //Arrange
            var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
            var width = 500;
            var height = 100;

            //Act
            var result = (PDF)PDForge.Create()
                                .SetDimensions(width, height, Unit.INCH);
            //Assert
            Assert.AreEqual(width*72, result.width);
            Assert.AreEqual(height * 72, result.height);
        }

        [Test]
        [Author("Can")]
        [Description("Usecase alternatief scenario stap 3a : Geen afmetingen aangegeven")]
        public void WhenSetDimensionsIsNotCalled_ThenReturnSKDocumentWithDefaultDimensions()
        {
            //Arrange
            var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
            var defaultWitdh = 595.44f;
            var defaultHeight = 941.68f;

            //Act
            var result = (PDF)PDForge.Create();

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
            var margin = 10;
            var width = 10;
            var height = 20;
            var expectedRect = new SKRect(margin*72, margin * 72, (width - margin) * 72, (height - margin) * 72);
            //Act
            var result = (PDF)PDForge.Create()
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
            //Assert
            Assert.DoesNotThrow(() =>
            //Act
            PDForge.Create()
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

        [Test]
        public void integratieTest()
        {
            PDForge.Create()
                .SetDocumentName("IntegratieTest")
                .SetDimensions(210, 297, Unit.CM)
                .SetMargins(20, Unit.CM)
                .AddPage((Action) => { })
                .GeneratePDF();
        }
    }
}
