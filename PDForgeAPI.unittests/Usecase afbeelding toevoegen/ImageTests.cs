namespace PDForgeAPI.unittests.Usecase_Genereer_PDF_Met_Afbeelding;

using PDForgeAPI.Document.Interfaces;
using NUnit.Framework;
using NSubstitute;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;
using System;
using System.IO;

{
    [TestFixture]
    public class ImageTests
    {
        private SKCanvas mockCanvas;
        private ElementContainer container;

        [SetUp]
        public void SetUp()
        {
            mockCanvas = Substitute.For<SKCanvas>();
            container = new ElementContainer();
        }
        
        [Test]
        [Author("Frej Keyser")]
        [Description("Verifies that an image with a valid path is correctly added to the list of elements.")]
        public void WhenAddImageElement_ThenShouldBeStoredInContainer()
        {
            // Arrange
            var imagePath = "path/to/valid/image.png";
            var image = new Image(imagePath);
            var expectedElementCount = 1;

            // Act
            container.Elements.Add(image);

            // Assert
            Assert.AreEqual(expectedElementCount, container.Elements.Count);
            Assert.IsInstanceOf<Image>(container.Elements[0]);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Verifies that an image with a valid path is correctly added to the canvas")]
        public void WhenSetValidImagePath_ThenShouldAddImage()
        {
            // Arrange
            var imagePath = "path/to/valid/image.png";
            var image = new Image(imagePath);

            // Act
            image.Draw(mockCanvas, 0, 0);

            // Assert
            mockCanvas.Received(1).DrawImage(Arg.Any<SKImage>(), Arg.Any<SKRect>());
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Checks the behavior when an invalid image path is provided.")]
        public void WhenSetInvalidImagePath_ThenShouldShowFileNotFoundError()
        {
            // Arrange
            var imagePath = "path/to/invalid/image.png";
            var image = new Image(imagePath);

            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => image.Draw(mockCanvas, 0, 0));
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Ensures an error is thrown for unsupported image formats.")]
        public void WhenSetUnsupportedImageFormat_ThenShouldShowUnsupportedFormatError()
        {
            // Arrange
            var imagePath = "path/to/unsupported/image.bmp";
            var image = new Image(imagePath);

            // Act & Assert
            Assert.Throws<UnsupportedImageFormatException>(() => image.Draw(mockCanvas, 0, 0));
        }
        
        [Test]
        [Author("Frej Keyser")]
        [Description("Tests the handling of custom DPI and scaling for an image.")]
        public void WhenSetCustomDpi_ThenShouldScaleImageAccordingly()
        {
            // Arrange
            var imagePath = "path/to/valid/image.png";
            var customDpi = 150;
            var expectedScaleFactor = customDpi / 96f;
            var image = new Image(imagePath);
            image.SetDpi(customDpi);
            image.SetDimensions(0, 0, 200, 100);

            // Act
            image.Draw(mockCanvas, 0, 0);
            var expectedRect = new SKRect(0, 0, 200 * expectedScaleFactor, 100 * expectedScaleFactor);

            // Assert
            mockCanvas.Received(1).DrawImage(Arg.Any<SKImage>(), expectedRect);
        }
        
        [Test]
        [Author("Frej Keyser")]
        [Description("Tests adding an image provided as a binary array. Checks for successful processing or appropriate error handling.")]
        public void WhenSetImageAsBinaryArray_ThenShouldProcessOrError()
        {
            // Arrange
            byte[] validImageData = File.ReadAllBytes("path/to/valid/image.png");
            byte[] invalidImageData = new byte[] { 1, 2, 3 };
            var image = new Image();

            // Act & Assert - Valid Image Data
            Assert.DoesNotThrow(() => image.LoadFromByteArray(validImageData));
            image.Draw(mockCanvas, 0, 0);
            mockCanvas.Received(1).DrawImage(Arg.Any<SKImage>(), Arg.Any<SKRect>());

            // Act & Assert - Invalid Image Data
            Assert.Throws<InvalidImageDataException>(() => image.LoadFromByteArray(invalidImageData));
        }
        
        [Test]
        [Author("Frej Keyser")]
        [Description("Tests adding an image provided as a stream. Verifies successful addition to the ElementContainer.")]
        public void WhenSetImageAsStream_ThenShouldAddImage()
        {
            // Arrange
            var imagePath = "path/to/valid/image.png";
            using (var imageStream = new FileStream(imagePath, FileMode.Open))
            {
                var image = new Image();
                var expectedElementCount = 1;

                // Act
                image.LoadFromStream(imageStream);
                container.Elements.Add(image);

                // Assert
                Assert.AreEqual(expectedElementCount, container.Elements.Count);
                Assert.IsInstanceOf<Image>(container.Elements[0]);
            }
        }
        
        [Test]
        [Author("Frej Keyser")]
        [Description("Tests the system's response to an unreadable stream. An appropriate error message or exception should be thrown.")]
        public void WhenSetUnreadableStream_ThenShouldShowReadStreamError()
        {
            // Arrange
            var unreadableStream = new MemoryStream(new byte[] { 0, 1, 2 }); // Creating a stream that doesn't represent a valid image
            var image = new Image();

            // Act & Assert
            Assert.Throws<ReadStreamErrorException>(() => image.LoadFromStream(unreadableStream));
        }
        
        [Test]
        [Author("Frej Keyser")]
        [Description("Verifies that the default quality setting is used when no specific quality is set.")]
        public void WhenSetNoSpecificQuality_ThenShouldUseDefaultQuality()
        {
            // Arrange
            var image = new Image("path/to/valid/image.png");
            var defaultQuality = Image.DefaultQuality;

            // Act & Assert
            Assert.AreEqual(defaultQuality, image.Quality);
        }

        [Test]
        [Author("Frej Keyser")]
        [Description("Tests if the system defaults to pre-set DPI values when no DPI is specified.")]
        public void WhenSetNoSpecificDPI_ThenShouldUseDefaultDPI()
        {
            // Arrange
            var image = new Image("path/to/valid/image.png");
            var defaultDPI = Image.DefaultDPI;

            // Act & Assert
            Assert.AreEqual(defaultDPI, image.DPI);
        }
        
        [Test]
        [Author("Frej Keyser")]
        [Description("Ensures that default image dimensions are used when none are provided by the user.")]
        public void WhenSetNoDimensions_ThenShouldUseDefaultDimensions()
        {
            // Arrange
            var image = new Image("path/to/valid/image.png");
            var defaultDimensions = Image.DefaultDimensions;

            // Act & Assert
            Assert.AreEqual(defaultDimensions, image.Dimensions);
        }
        
        [Test]
        [Author("Frej Keyser")]
        [Description("Tests the handling of custom dimensions for an image.")]
        public void WhenSetCustomImageDimensions_ThenShouldUpdateDimensions()
        {
            // Arrange
            var imagePath = "path/to/valid/image.png";
            var customDimensions = new SKRect(0, 0, 200, 100);
            var image = new Image(imagePath);
            image.SetDimensions(0, 0, 200, 100);

            // Act
            image.Draw(mockCanvas, 0, 0);

            // Assert
            mockCanvas.Received(1).DrawImage(Arg.Any<SKImage>(), customDimensions);
        }
        
        [Test]
        [Author("Frej Keyser")]
        [Description("Evaluates the system's ability to handle custom quality and DPI settings.")]
        public void WhenSetCustomQualityAndDPI_ThenShouldApplySettings()
        {
            // Arrange
            var image = new Image("path/to/valid/image.png");
            var customQuality = 85;
            var customDPI = 150;

            // Act
            image.Quality = customQuality;
            image.Dpi = customDPI;

            // Assert
            Assert.AreEqual(customQuality, image.Quality);
            Assert.AreEqual(customDPI, image.Dpi);
        }
    }
}
