using NUnit.Framework;
using PDForge.Elements;
using PDForge.Utility;
using SkiaSharp;

namespace PDForge.unittests.Usecase_tekst_toevoegen

{
    [TestFixture]
    public class AddTextTest
    {

        private Text text;

        [SetUp]
        public void SetUp()
        {
            text = new Text("hello wlrd", 0);
        }

        [Test]
        [Author("Frej, Koen")]
        [Description("Usecase: genereren pdf met tekst; Zorgt ervoor dat SetAlignment de tekstuitlijning bijwerkt.")]
        public void WhenSetAlignment_ThenSetAlignment()
        {
            //arrange
            var expectedResult = new SKPaint();

            expectedResult.TextAlign = SKTextAlign.Left;

            //act

            text.SetAlignment(Alignment.Left);

            //assert
            Assert.AreEqual(text.Styling.TextAlign, expectedResult.TextAlign);
        }

        [Test]
        [Author("Frej")]
        [Description("Usecase: genereren pdf met tekst")]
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
        [Description("Usecase: genereren pdf met tekst")]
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
        [Description("Usecase: genereren pdf met tekst; Verifieert dat SetBold vetgedrukte tekst correct inschakelt.")]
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
        [Description("Usecase: genereren pdf met tekst; Test of SetTextColor de tekstkleur correct verandert.")]
        public void SetTextColor_ShouldUpdateColor()
        {
            // Arrange
            string color = "#FFFFFF";
            var expectedResult = new SKColor(255, 255, 255);

            // Act
            text.SetTextColor(color);

            // Assert
            Assert.AreEqual(expectedResult, text.Styling.Color);
        }


        [Test]
        [Author("Frej")]
        [Description("Usecase: genereren pdf met tekst; Bevestigt dat SetUnderline onderstreping van tekst inschakelt.)")]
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
        [Description("Controleert of SetStrikethrough doorhalen van tekst activeert.")]
        public void SetStrikethrough_ShouldEnableStrikethrough()
        {
            // Arrange
            var text = new Text("Sample", 0);

            // Act
            text.SetStrikethrough();

            // Assert
            Assert.IsTrue(text.isStrikethrough, "Strikethrough was not enabled.");
        }



        [Test]
        [Author("Frej")]
        [Description("Verifieert de toepassing van cursief op de tekst.")]
        public void SetItalics_ShouldEnableItalics()
        {
            // Arrange
            var text = new Text("Sample", 0);
            text.SetFont(Fonts.Arial);

            // Act
            text.SetItalics();

            // Assert
            Assert.IsTrue(text.Styling.Typeface.IsItalic, "Italics was not enabled.");
        }


        [Test]
        public void integration()
        {
            PDForge.Create()
                .SetDocumentName("LET US COOK!!!!")
                .AddPage(page =>
                {
                    page.AddText(Placeholders.LoremIpsum, text =>
                    {
                        text.SetTextSize(20)
                        .SetFont(Fonts.TimesNewRoman)
                        .SetAlignment(Alignment.Center)
                        .SetTextColor(Colors.Red.Medium);
                    })
                    .AddText(Placeholders.LoremIpsum, text =>
                    {
                        text.SetTextSize(20)
                        .SetFont(Fonts.TimesNewRoman)
                        .SetBold()
                        .SetAlignment(Alignment.Center)
                        .SetTextColor(Colors.Red.Medium);
                    });
                })
                .GeneratePDF();
        }

    }
}



