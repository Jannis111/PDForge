using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using PDForgeAPI.Document.Document;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Document.Exceptions.Image;
using PDForgeAPI.Utility;
using SkiaSharp;
using System.Reflection;

namespace PDForgeAPI.unittests.Usecase_Genereer_PDF_met_Achtergrond
{

    public class GenereerPDFMetAchtergrond
    {
        string filePath;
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

            var directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location).Replace(@"file:/", string.Empty);
            var directoryOffimageFolder = directory.Replace(@"/bin/Debug/net7.0", string.Empty);
            filePath = Path.Combine(directoryOffimageFolder, "Usecase Genereer PDF met Achtergrond/images/Bill.jpeg");
        }

        [TearDown]
        public void TearDown()
        {
            document.Dispose();

            pdf = null;
            File.Delete("tempTestFile.pdf");
        }

        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 1: De ontwikkelaar geeft aan een background color aan te geven.")]
        public void WhenSetBackgroundColorCalled_ThenCreateBackground()
        {


            //Act
            pdf.SetBackgroundColor(Colors.Blue.Accent1);

            //Assert
            Assert.NotNull(pdf.backgroundBuilder);
            pdf.backgroundBuilder.Should().NotBeNull();

        }

        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 2: De ontwikkelaar kiest een kleur die geldig is.")]
        public void WhenSetBackgroundColor_ThenChangeVariableColor()
        {
            // arrange
            string color = Colors.Blue.Accent1;
            SKColor expectedResult = Colors.ToSKColor(color);
            //Act
            pdf.SetBackgroundColor(color);
            //Assert
            pdf.backgroundBuilder.color.Equals(expectedResult);

        }

        [Test]
        [Author("Jannis")]
        [Description("Alternatief scenario usecase stap 3: De ontwikkelaar kiest een ongeldige kleur.")]
        public void WhenToSKColorCalledWrongHexCodeColor_ThenThrowException()
        {
            //Assert
            Assert.Throws<ArgumentException>(() => pdf.SetBackgroundColor("test"));

        }


        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 4: De ontwikkelaar kiest een afbeelding als achtergrond.")]
        public void WhenSetBackgroundImageCalled_ThenCreateBackground()
        {
            //Act
            var result = pdf.SetBackgroundImage(filePath);

            //Assert
            Assert.IsNotNull(pdf.backgroundBuilder);

        }


        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 5: De ontwikkelaar geeft een filepath mee die de image variabele verandert.")]
        public void WhenSetBackgroundImageCalled_ThenChangeVariableImage()
        {
            // arrange

            pdf.SetBackgroundImage(filePath);


            //Assert
            Assert.IsNotNull(pdf.backgroundBuilder.image);


        }

        [Test]
        [Author("Jannis")]
        [Description("Alternatief scenario usecase stap 6: De ontwikkelaar geeft een foute path mee.")]
        public void WhenSetBackgroundImageWrongPath_ThenThrowException()
        {
            //Assert
            Assert.Throws<FileNotFoundException>(() => pdf.SetBackgroundImage("wrongPath"));
            //Act


        }

        [Test]
        [Author("Jannis")]
        [Description("Alternatief scenario unittest 7: De ontwikkelaar verwijst met de path naar een bastand dat geen image is.")]
        public void WhenSetBackgroundImageWrongFile_ThenThrowException()
        {

            Stream emptyStream = new MemoryStream();
            emptyStream.Write(new byte[0]);

            //Assert Act
            Assert.Throws<ReadStreamErrorException>(() => pdf.SetBackgroundImage(emptyStream));



        }

        [Test]
        [Author("Pascal")]
        [Description("Extra functie: De ontwikkelaar geeft een afbeelding en een opacity mee.")]
        public void WhenSetBackgroundImageAndOpacityCalled_ThenChangeVariableImageWithGivenOpacity()
        {
            // arrange
            var opacity = 0.5;

            //Act
            pdf.SetBackgroundImage(filePath, opacity);

            //Assert
            Assert.IsNotNull(pdf.backgroundBuilder.image);
            Assert.True(pdf.backgroundBuilder.image.GetType() == typeof(SKImage));

        }
    }
}