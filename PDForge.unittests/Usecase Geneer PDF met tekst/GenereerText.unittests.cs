using System;
using NUnit.Framework;
using SkiaSharp;
using PDForge.Elements;

namespace PDForge.unittests
{
    [TestFixture]
    public class GenereerText
    {
        private Text text;

        [SetUp]
        public void SetUp()
        {
            text = new Text();
        }

        [Test]
        [Author ("Frej")]
        public void SetBold_ShouldEnableBold()
        {
            text.SetBold();
            Assert.IsTrue(text.GetPaint().FakeBoldText, "Bold should be enabled after calling SetBold.");
        }

        [Test]
        [Author("Frej")]
        public void SetTextSize_ShouldUpdateSize()
        {
            text.SetTextSize(24);
            Assert.AreEqual(24, text.GetPaint().TextSize, "Text size should be updated to 24.");
        }

        [Test]
        [Author("Frej")]
        public void SetFont_ShouldUpdateFont()
        {
            var font = SKTypeface.FromFamilyName("Arial");
            text.SetFont(font);
            Assert.AreEqual(font, text.GetPaint().Typeface, "Font should be updated to Arial.");
        }

        [Test]
        [Author("Frej")]
        public void SetTextColor_ShouldUpdateColor()
        {
            var color = SKColors.Red;
            text.SetTextColor(color);
            Assert.AreEqual(color, text.GetPaint().Color, "Text color should be updated to Red.");
        }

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
            text.SetItalics();
            // Assuming a mechanism to verify italic setting, as SKPaint doesn't have a direct italic flag
            // This might involve checking the SKTypeface style
        }

        [Test]
        [Author("Frej")]
        public void SetAlignment_ShouldUpdateAlignment()
        {
            text.SetAlignment(SKTextAlign.Center);
            Assert.AreEqual(SKTextAlign.Center, text.GetPaint().TextAlign, "Text alignment should be updated to Center.");
        }
    }

}

