using System;
using NUnit.Framework;
using SkiaSharp;
using PDForge;
using PDForge.Document.Page;
using PDForge.Document;
using FluentAssertions;


namespace PDForge.unittests
{
    [TestFixture]
    public class GenerateText
    {
        private Text text;

        [SetUp]
        public void SetUp()
        {
            text = new Text();
        }

        [Test]
        public void WehnSetTextSizeIsCalledOnText_ThenTextSizeIsUpdated()
        {
            // Act
            text.SetTextSize(24);
            // Assert
            Assert.AreEqual(24, text.GetPaint().TextSize);
        }

        [Test]
        public void whenSetFontIsCalledOnText_ThenFontIsUpdated()
        {
            // Arrange
            var font = SKTypeface.FromFamilyName("Arial");
            // Act
            text.SetFont(font);
            // Assert
            Assert.AreEqual(font, text.GetPaint().Typeface);
        }

        [Test]
        public void WhenSetTextColorIsCalledOnText_ThenTextColorIsUpdated()
        {
            // Arrange
            var color = SKColors.Red;
            // Act
            text.SetTextColor(color);
            // Assert
            Assert.AreEqual(color, text.GetPaint().Color);
        }

        [Test]
        public void WhenSetAlignmentIsCalledOnText_ThenAlignmentIsUpdated()
        {
            text.SetAlignment(SKTextAlign.Center);
            Assert.AreEqual(SKTextAlign.Center, text.GetPaint().TextAlign, "Text alignment should be updated to Center.");
        }
        
        // the tests below probably don't work, as afaik you can't ask whether text is bold, etc.

        [Test]
        public void WhenSetBoldIsCalledOnText_ThenTextIsSetToBold()
        {
            // Act
            text.SetBold();
            // Assert
            Assert.IsTrue(text.GetPaint().FakeBoldText);
        }

        [Test]
        public void WhenSetUnderlineIsCalledOnText_ThenTextIsSetToUnderline()
        {
            // Act
            text.SetUnderline();
            // Assert
            Assert.IsTrue(text.GetPaint().UnderlineText);
        }

        [Test]
        public void WhenSetStrikethroughIsCalledOnText_ThenTextIsSetToStrikethrough()
        {
            // Act
            text.SetStrikethrough();
            // Assert
            Assert.IsTrue(text.GetPaint().StrikeThruText);
        }

        [Test]
        public void WhenSetItalicsIsCalledOnText_ThenTextIsSetToItalics()
        {
            // Act
            text.SetItalics();
            // Assert
            //?
        }
    }

}
