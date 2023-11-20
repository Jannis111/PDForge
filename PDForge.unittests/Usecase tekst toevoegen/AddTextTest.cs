using System;
using NUnit.Framework;
using SkiaSharp;
using PDForge.Elements;

namespace PDForge.unittests.Usecaseteksttoevoegen

{
    [TestFixture]
    public class AddTextTest
    {

        private Text text;

        [SetUp]
        public void SetUp()
        {
            text = new Text();
        }

        [Test]
        [Author("Frej, Koen")]
        public void WhenSetAlignment_ThenSetAlignment()
        {
            //arrange
            var expectedResult = new SKPaint();

            expectedResult.TextAlign = SKTextAlign.Left;

            //act

            text.SetAlignment(SKTextAlign.Left);

            //assert
            Assert.AreEqual(text.GetStyling().TextAlign, expectedResult.TextAlign);
        }

        [Test]
        [Author("Frej")]
        public void WhenSetFont_ThenShouldUpdateFont()
        {
            // Arrange
            var font = SKTypeface.FromFamilyName("Arial");

            // Act
            text.SetFont(font);
            var result = text.GetStyling().Typeface;

            // Assert
            Assert.AreEqual(result, font);
        }


        [Test]
        [Author("Frej")]
        public void SetTextSize_ShouldUpdateSize()
        {
            // Arrange
            var expectedResult = new SKPaint();
            expectedResult.TextSize = 12;

            // Act
            text.SetTextSize(12);

            // Assert
            Assert.AreEqual(text.GetStyling().TextSize, expectedResult.TextSize);
        }


        [Test]
        [Author("Frej")]
        public void SetBold_ShouldEnableBold()
        {
            // Arrange

            // Act
            text.SetBold();

            // Assert
            Assert.IsTrue(text.GetStyling().Typeface.IsBold);
        }



        [Test]
        [Author("Frej")]
        public void SetTextColor_ShouldUpdateColor()
        {
            // Arrange
            var color = SKColors.Red;

            // Act
            text.SetTextColor(color);

            // Assert
            Assert.AreEqual(color, text.GetStyling().Color);
        }


        [Test]
        [Author("Frej")]
        public void SetUnderline_ShouldEnableUnderline()
        {
            // Arrange

            // Act
            text.SetUnderline();

            // Assert
            Assert.IsNotNull(text.GetStyling().FontMetrics.UnderlinePosition);
        }


        [Test]
        [Author("Frej")]
        public void SetStrikethrough_ShouldEnableStrikethrough()
        {
            // Arrange

            // Act
            text.SetStrikethrough();

            // Assert
            Assert.IsNotNull(text.GetStyling().FontMetrics.StrikeoutPosition);
        }


        [Test]
        [Author("Frej")]
        public void SetItalics_ShouldEnableItalics()
        {
            // Arrange

            // Act
            text.SetItalics();

            // Assert
            Assert.IsTrue(text.GetStyling().Typeface.IsItalic);
        }

    }
}



