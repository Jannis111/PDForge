using NUnit.Framework;
using PDForgeAPI.Document.Exceptions.Image;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.unittests.Usecase_Genereer_PDF_Met_Afbeelding
{


    [TestFixture]
    public class ImageTests
    {
        private SKCanvas realCanvas;
        private ElementContainer container;
        private string filePath;

        /* Most unit tests don't work because of issue with filepath
         * This is a known issue and will be fixed in sprint 3
         */

        [SetUp]
        public void SetUp()
        {
            /*
            var info = new SKImageInfo(256, 256);
            var surface = SKSurface.Create(info);
            realCanvas = surface.Canvas;
            container = new ElementContainer();

            var directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);
            directory = directory.Replace("/", @"\");

            directory = directory.Replace(@"file:\", string.Empty);

            var directoryOffimageFolder = directory.Replace(@"\bin\Debug\net7.0", string.Empty);

            directoryOffimageFolder += ("\\Usecase afbeelding toevoegen\\images\\PDForge.png");
            filePath = directoryOffimageFolder.Replace(@"\", "/"); // change later
            filePath = '/' + filePath;
            */
        }

        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test wanneer er een ongeldig bestandspad wordt opgegeven een foutmelding komt dat het bestand niet gevonden is.")]
        public void WhenSetInvalidImagePath_ThenShouldShowFileNotFoundError()
        {
            // Arrange
            var imagePath = "/Users/frejkeyser/Desktop/nonexistantimage.png";

            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => new Image(imagePath));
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
            var image = new Image();

            // Act & Assert
            Assert.Throws<ReadStreamErrorException>(() => ImageLoader.LoadFromStream(unreadableStream));
        }

        /*
         * See topcomment for reason why this is commented out
         * 
        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test of er een Image met een valide bestandspad naar een afbeelding wordt toegevoegd aan de ElementContainer.")]
        public void WhenAddImageElement_ThenShouldBeStoredInContainer()
        {
            // Arrange
            var imagePath = "/Users/frejkeyser/Desktop/image.png";
            var image = new Image(imagePath);
            var expectedElementCount = 1;

            // Act
            container.elements.Add(image);

            // Assert
            Assert.AreEqual(expectedElementCount, container.elements.Count);
            Assert.IsInstanceOf<Image>(container.elements[0]);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test of er met succes een afbeelding aan het document wordt toevoegt aan de ElementContainer wanneer een geldig bestandspad wordt opgegeven.")]
        public void WhenSetValidImagePath_ThenShouldAddImage()
        {
            // Arrange
            var imagePath = "/Users/frejkeyser/Desktop/image.png";
            var image = new Image(imagePath);
            var info = new SKImageInfo(256, 256);
            var surface = SKSurface.Create(info);
            realCanvas = surface.Canvas;

            // Act
            image.Draw(realCanvas, 0, 0);

            // Assert
            Assert.DoesNotThrow(() => image.Draw(realCanvas, 0, 0));
        }


        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Valideert wanneer het afbeeldingsformaat niet wordt ondersteund (niet JPEG, PNG, WEBP). Moet een foutmelding verwachten over het niet-ondersteunde formaat.")]
        public void WhenSetUnsupportedImageFormat_ThenShouldShowUnsupportedFormatError()
        {
            // Arrange
            var imagePath = "/Users/frejkeyser/Desktop/image.bnp";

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
            Assert.AreEqual(customDpi, image.Dpi);

            var expectedScaleFactor = customDpi / 96f;
            var expectedScaledWidth = expectedWidth * expectedScaleFactor;
            var expectedScaledHeight = expectedScaledWidth;

            Assert.AreEqual(expectedScaledWidth, image.dimensions.Width);
            Assert.AreEqual(expectedScaledHeight, image.dimensions.Height);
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
            var imagePath = "/Users/frejkeyser/Desktop/image.png";
            using (var imageStream = new FileStream(imagePath, FileMode.Open))
            {
                var image = new Image();
                var expectedElementCount = 1;

                // Act
                ImageLoader.LoadFromStream(imageStream);
                container.elements.Add(image);

                // Assert
                Assert.AreEqual(expectedElementCount, container.elements.Count);
                Assert.IsInstanceOf<Image>(container.elements[0]);
            }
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
            Assert.AreEqual(defaultQuality, image.Quality);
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
            Assert.AreEqual(defaultDPI, image.Dpi);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Test of de standaard afbeeldingsafmetingen gebruikt worden wanneer deze niet worden opgegeven.")]
        public void WhenSetNoDimensions_ThenShouldUseDefaultDimensions()
        {
            // Arrange
            var image = new Image(filePath);
            var defaultDimensions = new SKRect(0, 0, 1024, 1024);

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
            image.Quality = customQuality;
            image.Dpi = customDPI;

            // Assert
            Assert.AreEqual(customQuality, image.Quality);
            Assert.AreEqual(customDPI, image.Dpi);
        }
        */
    }
}