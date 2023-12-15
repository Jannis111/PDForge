using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Document.Interfaces;
using SkiaSharp;

namespace PDForgeAPI.unittests.Usecase_Genereer_PDF
{
    public class GenereerPDF
    {
        PDF pdf;
        SKDocument document;

        [SetUp]
        public void Setup()
        {
            var creator = Substitute.For<IDocumentCreator>();
            document = SKDocument.CreatePdf("tempTestFile.pdf");
            creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);

            pdf = new PDF();
            pdf.documentCreator = creator;
        }

        [TearDown]
        public void TearDown()
        {
            if (document != null)
            {
                document.Dispose();
            }

            pdf = null;
            File.Delete("tempTestFile.pdf");
        }


        [Test]
        [Author("Can, Jannis en Pascal")]
        [Description("Usecase stap 1: De ontwikkelaar geeft aan een PDF bestand te willen creeëren")]
        public void WhenCreateIsCalled_ThenReturnNewPDFObject()
        {
            //Act
            var result = pdf;

            //Assert
            (result).Should().BeOfType<PDF>();
        }


        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 2: De ontwikkelaar geeft de naam van het document aan")]
        public void WhenSetDocumentNameIsCalled_ThenReturnSKDocumentWithGivenName()
        {
            //Arrange
            var name = "test" + (char)('A' + new Random().Next(26)) + new Random().NextDouble(); //random filename 

            //Act
            var result = (PDF)pdf
            .SetDocumentName(name);

            //Assert
            Assert.AreEqual(result.name, name);
        }



        [Test]
        [Author("Pascal")]
        [Description("Usecase alternatief scenario stap 2a: Ontwikkelaar geeft geen naam aan voor het bestand")]
        public void WhenSetDocumentNameIsNotCalled_ThenReturnSKDocumentWithDefaultName()
        {
            //Arange
            var expectedName = "untitled";
            //Act
            var result = pdf;
            Assert.AreEqual(result.name, expectedName);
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
            var result = (PDF)pdf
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
            var result = pdf;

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
            var margin = 3;
            var width = 10;
            var height = 20;
            var expectedMargin = margin * 72; //for unit Inch

            //Act
            var result = (PDF)pdf
                .SetDimensions(width, height, Unit.INCH)
                .SetMargins(margin, Unit.INCH);

            //assert
            Assert.AreEqual(result.margin, expectedMargin);
        }

        [Test]
        [Author("Jannis Geerts")]
        [Description("Usecase alternatief scenario stap 4a: De ontwikkelaar geeft geen marges aan bij de pagina")]
        public void WhenSetMarginsIsNotCalled_ThenReturnSKDocumentWithDefaultMargins()
        {
            //arrange
            var expectedMargin = 72;

            //act
            PDF result = pdf;

            //assert
            Assert.AreEqual(result.margin, expectedMargin);
        }

        [Test]
        [Author("Can")]
        [Description("Usecase stap 5: De ontwikkelaar geeft aan een nieuwe pagina toe te willen voegen aan het bestand")]
        public void WhenAddPageIsCalled_ThenReturnSKDocumentWithAddedPage()
        {
            //Act
            var result = (PDF)pdf
                .AddPage(action => { });

            //Assert
            Assert.AreEqual(result.nPages, 1);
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
            pdf
                       .SetDimensions(width, height, Unit.CM)
                       .SetMargins(5, Unit.CM)
                       .SaveAsStream()
                       );
        }


        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 7: De ontwikkelaar geeft aan de pdf te willen genereren")]
        public void WhenGenerateIsCalledWithPage_ThenThrowNoException()
        {
            //Assert
            Assert.DoesNotThrow(() =>
            //Act
            pdf
                .AddPage((page) => { })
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
            pdf
            .AddPage((page) => { })
            .SaveToFilePath(wrongPath)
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
                       pdf
                       .SetMargins(margin, Unit.CM)
                       .AddPage((page) => { })
                       );
        }
    }
}