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

        public AddTextTest()
        {
            text = new Text();
        }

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
            Assert.AreEqual(text.GetStyling(), expectedResult);
        }

        [Test]
        [Author("frje")]
        public void WhenSetFont_ThenShouldUpdateFont()
        {
            // Arrange
            var text = new Text();
            var font = SKTypeface.FromFamilyName("Arial");

            // Act
            text.SetFont(font);
            var styling = text.GetStyling().Typeface;

            // Assert
            Assert.AreEqual(font, styling);
        }



        [Test]
        [Author("Frej")]
        public void SetTextSize_ShouldUpdateSize()
        {
            var expectedResult = new SKPaint();
            expectedResult.TextSize = 12;

            text.SetTextSize(12);
            Assert.AreEqual(text.GetStyling().TextSize,expectedResult.TextSize);
        }

        //public void SetBold_ShouldEnableBold()
        //{
        //    text.SetBold();
        //    Assert.IsTrue(text.GetStyling().Equals);
        //}



        [Test]
        [Author("Frej")]
        public void SetFont_ShouldUpdateFont()
        {
            var font = SKTypeface.FromFamilyName("Arial");
            text.SetFont(font);
            Assert.AreEqual(font, text.GetStyling().Typeface, "Font should be updated to Arial.");
        }

        //[Test]
        //[Author("Frej")]
        //public void SetTextColor_ShouldUpdateColor()
        //{
        //    var color = SKColors.Red;
        //    text.SetTextColor(color);
        //    Assert.AreEqual(color, text.GetPaint().Color, "Text color should be updated to Red.");
        //}

        //[Test]
        //public void SetUnderline_ShouldEnableUnderline()
        //{
        //    text.SetUnderline();
        //    Assert.IsTrue(text.GetPaint().UnderlineText, "Underline should be enabled after calling SetUnderline.");
        //}

        //[Test]
        //public void SetStrikethrough_ShouldEnableStrikethrough()
        //{
        //    text.SetStrikethrough();
        //    Assert.IsTrue(text.GetPaint().StrikeThruText, "Strikethrough should be enabled after calling SetStrikethrough.");
        //}

        [Test]
        [Author("Frej")]
        public void SetItalics_ShouldEnableItalics()
        {
            //text.SetItalics();
            // Assuming a mechanism to verify italic setting, as SKPaint doesn't have a direct italic flag
            // This might involve checking the SKTypeface style
        }

        [Test]
        [Author("Frej")]
        //public void SetAlignment_ShouldUpdateAlignment()
        //{
        //    text.SetAlignment(SKTextAlign.Center);
        //    Assert.AreEqual(SKTextAlign.Center, text.styling().TextAlign, "Text alignment should be updated to Center.");
        //}


    }
}



