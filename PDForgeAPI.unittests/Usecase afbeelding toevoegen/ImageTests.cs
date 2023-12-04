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
        [Description("Tests the handling of custom quality for an image.")]

        public void WhenSetQuality_ThenPropertyShouldBeUpdated()
        {
            // Arrange
            var imagePath = "path/to/valid/image.png";
            var expectedQuality = 80;
            var image = new Image(imagePath);

            // Act
            image.Quality = expectedQuality;

            // Assert
            Assert.AreEqual(expectedQuality, image.Quality);
        }
    }
}
