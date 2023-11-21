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
        public void WhenSetAlignmentIsCalled_ThenSetAlignment()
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
        public void WhenSetFontIsCalled_ThenUpdateFont()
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
        public void WhenSetTextSizeIsCalled_ThenUpdateSize()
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
        public void WhenSetBoldIsCalled_ThenEnableBold()
        {
            // Act
            text.SetBold();

            // Assert
            Assert.IsTrue(text.GetStyling().Typeface.IsBold);
        }



        [Test]
        [Author("Frej")]
        public void WhenSetTextColorIsCalled_ThenUpdateColor()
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
        public void WhenSetUnderlineIsCalled_ThenEnableUnderline()
        {
            // Arrange

            // Act
            text.SetUnderline();

            // Assert
            Assert.IsNotNull(text.GetStyling().FontMetrics.UnderlinePosition);
        }


        [Test]
        [Author("Frej")]
        public void WhenSetStrikethroughIsCalled_ThenEnableStrikethrough()
        {
            // Arrange

            // Act
            text.SetStrikethrough();

            // Assert
            Assert.IsNotNull(text.GetStyling().FontMetrics.StrikeoutPosition);
        }


        [Test]
        [Author("Frej")]
        public void WhenSetItalicsIsCalled_ThenEnableItalics()
        {
            // Arrange

            // Act
            text.SetItalics();

            // Assert
            Assert.IsTrue(text.GetStyling().Typeface.IsItalic);
        }

    }
}