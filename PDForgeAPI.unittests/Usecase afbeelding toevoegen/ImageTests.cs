using PDForgeAPI.Document.Exceptions.Image;
using PDForgeAPI.Document.Interfaces;
using NUnit.Framework;
using NSubstitute;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;
using System;
using System.IO;
using System.Reflection;
using PDForgeAPI.Document;
using PDForgeAPI.Utility;

namespace PDForgeAPI.unittests.Usecase_Genereer_PDF_Met_Afbeelding
{


    [TestFixture]
    public class ImageTests
    {
        private SKCanvas realCanvas;
        private ElementContainer container;
        private string filePath;

        [SetUp]
        public void SetUp()
        {
            var info = new SKImageInfo(524, 524);
            var surface = SKSurface.Create(info);
            realCanvas = surface.Canvas;
            container = new ElementContainer();

            var directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);
            directory = directory.Replace("/", @"\");

            directory = directory.Replace(@"file:\", string.Empty);

            var directoryOffimageFolder = directory.Replace(@"\bin\Debug\net7.0", string.Empty);

            directoryOffimageFolder += ("\\Usecase afbeelding toevoegen\\images\\PDForge.png");
            filePath = directoryOffimageFolder.Replace(@"\", "/"); // important to look at the differences between windows and mac for this
            filePath = '/' + filePath;
        }

        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test of er een Image met een valide bestandspad naar een afbeelding wordt toegevoegd aan de ElementContainer.")]
        public void WhenAddImageElement_ThenShouldBeStoredInContainer()
        {
            // Arrange
           
            var image = new Image(filePath);
            var expectedElementCount = 1;

            // Act
            container.Elements.Add(image);

            // Assert
            Assert.AreEqual(expectedElementCount, container.Elements.Count);
            Assert.IsInstanceOf<Image>(container.Elements[0]);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test of er met succes een afbeelding aan het document wordt toevoegt aan de ElementContainer wanneer een geldig bestandspad wordt opgegeven.")]
        public void WhenSetValidImagePath_ThenShouldAddImage()
        {
            // Arrange
            var image = new Image(filePath);

            // Act
            image.Draw(realCanvas, 0, 0);

            // Assert
            Assert.DoesNotThrow(() => image.Draw(realCanvas, 0, 0));
        }


        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test wanneer er een ongeldig bestandspad wordt opgegeven een foutmelding komt dat het bestand niet gevonden is.")]
        public void WhenSetInvalidImagePath_ThenShouldShowFileNotFoundError()
        {
            // Arrange
            var imagePath = "/anonexistingfolder/anonexistantimage.png";

            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => new Image(imagePath));
        }


        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Valideert wanneer het afbeeldingsformaat niet wordt ondersteund (niet JPEG, PNG, WEBP). Moet een foutmelding verwachten over het niet-ondersteunde formaat.")]
        public void WhenSetUnsupportedImageFormat_ThenShouldShowUnsupportedFormatError()
        {
            // Arrange
            var imagePath = filePath+"exe";

            // Act & Assert
            Assert.Throws<UnsupportedImageFormatException>(() => new Image(imagePath));
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Valideert het gebruik van zelfgedefinieerde DPI en scaling voor een afbeelding")]
        public void WhenSetCustomDpi_ThenShouldScaleImageAccordingly()
        {
            // Arrange
            var customDpi = 150;
            var expectedWidth = 60;
            var image = new Image(filePath);
            image.SetDpi(customDpi);

            // Act
            image.SetDimensions(0, 0, expectedWidth);
            image.Draw(realCanvas, 0, 0);

            // Assert
            Assert.AreEqual(customDpi, image.dpi);

            var expectedScaleFactor =  96f / customDpi;
            var expectedScaledWidth = expectedWidth * expectedScaleFactor;

            Assert.AreEqual(expectedScaledWidth, image.dimensions.Width);
        }


        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test het toevoegen van een afbeelding die als binaire array wordt aangeleverd. Controleert op succesvolle toevoeging of passende foutafhandeling.")]
        public void WhenSetImageAsBinaryArray_ThenShouldProcessOrError()
        {
            // Arrange
            byte[] validImageData = File.ReadAllBytes(filePath);
            byte[] invalidImageData = new byte[] { 1, 2, 3 };
            var image = new Image(validImageData);


            // Act & Assert - Valid Image Data
            Assert.DoesNotThrow(() => ImageLoader.LoadFromByteArray(validImageData));
            image.Draw(realCanvas, 0, 0);

            // Act & Assert - Invalid Image Data
            Assert.Throws<InvalidOperationException>(() => ImageLoader.LoadFromByteArray(invalidImageData));
        }

        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test de functionaliteit van het toevoegen van een afbeelding die als stream wordt gegeven. Verifieert succesvolle toevoeging aan de ElementContainer.")]
        public void WhenSetImageAsStream_ThenShouldAddImage()
        {
            // Arrange
            using (var imageStream = new FileStream(filePath, FileMode.Open))
            {
                var image = new Image(imageStream);
                var expectedElementCount = 1;

                imageStream.Position = 0;

                // Act
                ImageLoader.LoadFromStream(imageStream);
                container.Elements.Add(image);

                // Assert
                Assert.AreEqual(expectedElementCount, container.Elements.Count);
                Assert.IsInstanceOf<Image>(container.Elements[0]);
            }
        }


        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Controleert de reactie van het systeem op een onleesbare stream. Er moet een passende foutmelding worden weergegeven.")]
        public void WhenSetUnreadableStream_ThenShouldShowReadStreamError()
        {
            // Arrange
            var unreadableStream =
                new MemoryStream(new byte[] { 0, 1, 2 });
            

            // Act & Assert
            Assert.Throws<ReadStreamErrorException>(() => new Image(unreadableStream));
            Assert.Throws<ReadStreamErrorException>(() => ImageLoader.LoadFromStream(unreadableStream));
        }

        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Verifieert dat het systeem standaard kwaliteitsinstellingen gebruikt wanneer er geen specifieke kwaliteit door de gebruiker wordt opgegeven.")]
        public void WhenSetNoSpecificQuality_ThenShouldUseDefaultQuality()
        {
            // Arrange
            var image = new Image("/Users/frejkeyser/Desktop/image.png");
            var defaultQuality = Image.DefaultQuality;

            // Act & Assert
            Assert.AreEqual(defaultQuality, image.quality);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test het gedrag van het systeem wanneer DPI niet is gespecificeerd. Het zou moeten terugvallen op vooraf ingestelde DPI-waarden.")]
        public void WhenSetNoSpecificDPI_ThenShouldUseDefaultDPI()
        {
            // Arrange
            var image = new Image("/Users/frejkeyser/Desktop/image.png");
            var defaultDPI = Image.DefaultDpi;

            // Act & Assert
            Assert.AreEqual(defaultDPI, image.dpi);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Test of de standaard afbeeldingsafmetingen gebruikt worden wanneer deze niet worden opgegeven.")]
        public void WhenSetNoDimensions_ThenShouldUseDefaultDimensions()
        {
            // Arrange
            var image = new Image(filePath);
            var defaultDimensions = new SKRect(0, 0, image.defaultWidth, image.defaultWidth);

            // Act & Assert
            Assert.AreEqual(defaultDimensions, image.dimensions);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test het toevoegen van een afbeelding met door de gebruiker gespecificeerde afmetingen om de functionaliteit van aangepaste afmetingen te verifiëren.")]
        public void WhenSetCustomImageDimensions_ThenShouldUpdateDimensions()
        {
            // Arrange
            var imagePath = "/Users/frejkeyser/Desktop/image.png";
            var customDimensions = new SKRect(0, 0, 200, 200);
            var image = new Image(imagePath);
            image.SetDimensions(0, 0, 200);

            // Act
            Assert.DoesNotThrow(() => image.Draw(realCanvas, 0, 0));

            // Assert
            Assert.AreEqual(customDimensions.Left, image.dimensions.Left);
            Assert.AreEqual(customDimensions.Top, image.dimensions.Top);
            Assert.AreEqual(customDimensions.Width, image.dimensions.Width);

        }


        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test het toevoegen van een afbeelding met door de gebruiker gespecificeerde afmetingen om de functionaliteit van aangepaste afmetingen te verifiëren.")]
        public void WhenSetCustomAbsoluteImageDimensions_ThenShouldUpdateDimensions()
        {
            // Arrange
            var imagePath = "/Users/frejkeyser/Desktop/image.png";
            var customDimensions = new SKRect(0, 0, 200, 200);
            var image = new Image(imagePath);
            image.SetAbsoluteDimensions(0, 0, 200, 200);

            // Act
            Assert.DoesNotThrow(() => image.Draw(realCanvas, 0, 0));

            // Assert
            Assert.AreEqual(customDimensions, image.dimensions);

        }


        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test het vermogen van het systeem om door de gebruiker gespecificeerde kwaliteits- en DPI-instellingen in te stellen.")]
        public void WhenSetCustomQualityAndDPI_ThenShouldApplySettings()
        {
            // Arrange
            var image = new Image("/Users/frejkeyser/Desktop/image.png");
            var customQuality = 85;
            var customDPI = 150;

            // Act
            image.quality = customQuality;
            image.dpi = customDPI;

            // Assert
            Assert.AreEqual(customQuality, image.quality);
            Assert.AreEqual(customDPI, image.dpi);
        }


        [Test]
        public void IntegrationTesting()
        {
            string testFilePath = filePath;
            PDForge.Create().SetMargins(2, Unit.CM)
                .AddPage(pageBuilder =>
                {
                    pageBuilder.AddBody(body =>
                    {
                        body.AddImage(testFilePath, imageConfiguration => { imageConfiguration.SetDimensions(0,0,200); });
                        body.AddText(Placeholders.LoremIpsum,
                            builder => builder.SetItalics().SetUnderline().SetStrikethrough());
                        body.AddImage(testFilePath,
                            imageConfiguration => { imageConfiguration.SetDpi(15000); });

                        body.AddText(Placeholders.LoremIpsum,
                            builder => builder.SetItalics().SetUnderline().SetStrikethrough());
                    });
                })
                .GeneratePDF();
        }
    }
}