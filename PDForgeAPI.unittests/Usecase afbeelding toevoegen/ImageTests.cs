using NUnit.Framework;
using PDForgeAPI.Document.Exceptions.Image;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Utility;
using SkiaSharp;
using System.Reflection;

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
            filePath = Path.Combine(TestContext.CurrentContext.TestDirectory, "Usecase afbeelding toevoegen", "TestImages", "PDForge.png");
        }

        [TearDown]
        public void TearDown()
        {
            realCanvas.Dispose();
            container = null;
        }

        // Method providing the test cases
        private static IEnumerable<Object> testImages()
        {
            //filepath
            yield return Path.Combine(TestContext.CurrentContext.TestDirectory, "Usecase afbeelding toevoegen", "TestImages", "PDForge.png");

            //stream
            yield return new MemoryStream(File.ReadAllBytes(Path.Combine(TestContext.CurrentContext.TestDirectory, "Usecase afbeelding toevoegen", "TestImages", "PDForge.png")));

            //byte array
            yield return File.ReadAllBytes(Path.Combine(TestContext.CurrentContext.TestDirectory, "Usecase afbeelding toevoegen", "TestImages", "PDForge.png"));

            //SKImage
            yield return SKImage.FromEncodedData(Path.Combine(TestContext.CurrentContext.TestDirectory, "Usecase afbeelding toevoegen", "TestImages", "PDForge.png"));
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
            "Test of er een Image met een valide bestandspad naar een afbeelding wordt toegevoegd aan de ElementContainer.")]
        public void WhenAddImageElement_ThenShouldBeStoredInContainer()
        {
            // Arrange
            var image = new Image(filePath);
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
            var image = new Image(filePath);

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
            var imagePath = filePath + "exe";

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

            var expectedScaleFactor = 96f / customDpi;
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



            // Act & Assert
            Assert.DoesNotThrow(() => container.AddImage(validImageData, image => { }));
            image.Draw(realCanvas, 0, 0);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => container.AddImage(invalidImageData, image => { }));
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
                var result = container.AddImage(imageStream, image => { });

                // Assert
                Assert.AreEqual(expectedElementCount, result.elements.Count);
                Assert.IsInstanceOf<Image>(result.elements[0]);
            }
        }

        [Test]
        [Author("Frej Keyser")]
        [Description(
            "Test het gedrag van het systeem wanneer DPI niet is gespecificeerd. Het zou moeten terugvallen op vooraf ingestelde DPI-waarden.")]
        public void WhenSetNoSpecificDPI_ThenShouldUseDefaultDPI()
        {
            // Arrange
            var image = new Image(filePath);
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
            var customDimensions = new SKRect(0, 0, 200, 200);
            var image = new Image(filePath);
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
            var customDimensions = new SKRect(0, 0, 200, 200);
            var image = new Image(filePath);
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
        public void WhenSetCustomDpi_ThenShouldSetCustomDpi()
        {
            // Arrange
            var image = new Image(filePath);
            var customDpi = 150;

            // Act
            image.dpi = customDpi;

            // Assert
            Assert.AreEqual(customDpi, image.dpi);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Check of het aanroepen van de constructor van Image met een SKImage als parameter de skImage property in Image zet")]
        public void WhenConstructor_WithSKImage_ShouldSetSkImage()
        {
            // Arrange
            var skImage = SKImage.FromEncodedData(filePath);

            // Act
            var image = new Image(skImage);

            // Assert
            Assert.IsNotNull(image.skImage);

        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Check of het zetten van de positie van Image daadwerkelijk de positie zet")]
        public void WhenPositionSet_ShouldUpdatePositions()
        {
            // Arrange
            int xPos = 20;
            int yPos = 20;
            var image = new Image(filePath);
            image.SetPosition(xPos, yPos);

            // Act
            image.Draw(realCanvas, 10, 10);

            // Assert
            Assert.AreEqual(xPos, image.dimensions.Left);
            Assert.AreEqual(yPos, image.dimensions.Top);
            Assert.IsTrue(image.positionSet);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Checkt wanneer een afbeelding een te grote resolutie heeft het zetten van de afbeelding in Image een exception gooit")]
        public void WhenConstructorCalledWithHighResolutionImage_ShouldThrowException()
        {

            // Arrange
            var highWidth = 6000;
            var highHeight = 6000;
            var highResImageInfo = new SKImageInfo(highWidth, highHeight);
            var highResImage = SKImage.Create(highResImageInfo);

            // Act & Assert
            var ex = Assert.Throws<Exception>(() => new Image(highResImage));
            Assert.IsTrue(ex.Message.Contains($"Image resolution is too high. Maximum allowed resolution is {Image.MaxResolution}"));
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Check of de methode de y-waarde daadwerkelijk teruggeeft")]
        public void WhenGetLastY_ShouldReturnCorrectValue()
        {
            // Arrange
            var image = new Image(filePath);
            var expectedLastYPosition = 0;

            // Act
            var lastY = image.GetLastY();

            // Assert
            Assert.AreEqual(expectedLastYPosition, lastY);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Check of de CalculateHeight methode de hoogte van de Image correct bepaalt met de aspect ratio")]
        public void WhenCalculateHeight_GivenWidth_ShouldReturnCorrectHeight()
        {
            // Arrange
            var image = new Image(filePath);
            var width = 100f;
            var expectedHeight = width / image.aspectRatio;

            // Act
            var height = image.CalculateHeight(width);

            // Assert
            Assert.AreEqual(expectedHeight, height);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Check of het zetten van de alignment van Image daadwerkelijk de alignment zet")]
        [TestCase(Alignment.Center)]
        [TestCase(Alignment.Right)]
        [TestCase(Alignment.Left)]
        public void WhenSetAlignment_ShouldSetAlignment(Alignment alignment)
        {
            // Arrange
            var image = new Image(filePath);
            image.SetAlignment(alignment);

            // Act

            // Assert
            Assert.AreEqual(alignment, image.alignment);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Check of het zetten van het tekenen van een lege SKImage en zorgt voor een bepaalde exception")]
        public void WhenNullSkImage_ShouldThrowFileNotFoundException()
        {

            // Arrange
            var image = new Image(filePath);
            SetSkImageToNull(image);


            // Act & Assert
            var ex = Assert.Throws<System.Exception>(() => image.Draw(realCanvas, 0, 10));
            Assert.IsInstanceOf<FileNotFoundException>(ex.InnerException);
        }

        private void SetSkImageToNull(Image image)
        {
            var skImageField = typeof(Image).GetField("skImage", BindingFlags.NonPublic | BindingFlags.Instance);
            skImageField.SetValue(image, null);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Check dat wanneer een afbeelding te groot is voor het document er een exception wordt gegooid")]
        public void WhenImageExceedsCanvasBounds_ShouldThrowImageExceedsDocumentBoundsException()
        {
            // Arrange
            var largeWidth = 5001;
            var largeHeight = 5001;
            var image = new Image(filePath);
            image.SetDpi(96);
            image.SetAbsoluteDimensions(0, 0, largeWidth, largeHeight);

            // Act & Assert
            var ex = Assert.Throws<System.Exception>(() => image.Draw(realCanvas, 0, 10));
            Assert.IsInstanceOf<ImageExceedsDocumentBoundsException>(ex.InnerException);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Check wanneer een Image wordt getekend met een null SKImage er een exception wordt gegooid")]
        public void Draw_WithNullSkImage_ShouldThrowFileNotFoundException()
        {
            // Arrange
            var image = new Image(filePath);
            SetSkImageToNull(image);

            // Act & Assert
            var ex = Assert.Throws<System.Exception>(() => image.Draw(realCanvas, new SKRect(20, 0, 40, 100)));
            Assert.IsInstanceOf<FileNotFoundException>(ex.InnerException);
        }
    }
}