using System;
using NUnit.Framework;
using SkiaSharp;
using PDForge.Elements;

namespace PDForge.unittests.Usecase_tekst_toevoegen

{
    [TestFixture]
    public class AddTextTest
    {

        private Text text;

        [SetUp]
        public void SetUp()
        {
            text = new Text("hello wlrd", new SKPoint(50,50));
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
            Assert.AreEqual(text.Styling.TextAlign, expectedResult.TextAlign);
        }

        [Test]
        [Author("Frej")]
        public void WhenSetFont_ThenShouldUpdateFont()
        {
            // Arrange
            var font = SKTypeface.FromFamilyName("Arial");

            // Act
            text.SetFont(Fonts.Arial);
            var result = text.Styling.Typeface;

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
            Assert.AreEqual(text.Styling.TextSize, expectedResult.TextSize);
        }


        [Test]
        [Author("Frej")]
        public void SetBold_ShouldEnableBold()
        {
            // Arrange

            // Act
            text.SetBold();

            // Assert
            Assert.IsTrue(text.Styling.FakeBoldText);
        }



        [Test]
        [Author("Frej")]
        public void SetTextColor_ShouldUpdateColor()
        {
            // Arrange
            string color = "#FFFFFF";
            var expectedResult = new SKColor(255,255,255);

            // Act
            text.SetTextColor(color);

            // Assert
            Assert.AreEqual(expectedResult, text.Styling.Color);
        }


        [Test]
        [Author("Frej")]
        public void SetUnderline_ShouldEnableUnderline()
        {
            // Arrange


            // Act
            text.SetUnderline();

            // Assert
            Assert.IsNotNull(text.Styling.FontMetrics.UnderlinePosition);
        }


        [Test]
        [Author("Frej")]
        public void SetStrikethrough_ShouldEnableStrikethrough()
        {
            // Arrange
            var text = new Text("Sample", new SKPoint(0, 0));

            // Act
            text.SetStrikethrough();

            // Assert
            Assert.IsTrue(text.isStrikethrough, "Strikethrough was not enabled.");
        }



        [Test]
        [Author("Frej")]
        public void SetItalics_ShouldEnableItalics()
        {
            // Arrange
            var text = new Text("Sample", new SKPoint(0, 0));
            text.SetFont("Arial"); // Assuming Arial is a valid font

            // Act
            text.SetItalics();

            // Assert
            Assert.IsTrue(text.Styling.Typeface.IsItalic, "Italics was not enabled.");
        }


    }
}



