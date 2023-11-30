using System.Drawing;
using NUnit.Framework;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.unittests.Usecase_tekst_toevoegen

{
    [TestFixture]
    public class AddTextTest
    {

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        //value is changed in SetUp method of testclass so it will never be null
        private Text text;


        [SetUp]
        public void SetUp()
        {
            text = new Text("hello wlrd");
        }

        [Test]
        [Author("Frej, Koen")]
        [Description("Usecase: genereren pdf met tekst; Zorgt ervoor dat SetAlignment de tekstuitlijning bijwerkt.")]
        public void WhenSetAlignment_ThenSetAlignment()
        {
            //arrange
            var expectedResult = new SKPaint
            {
                TextAlign = SKTextAlign.Left
            };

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
            var expectedResult = new SKPaint
            {
                TextSize = 12
            };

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
            text.SetFont(Fonts.Arial);

            // Act
            text.SetItalics();

            // Assert
            Assert.IsTrue(text.Styling.Typeface.IsItalic, "Italics was not enabled.");
        }

        [Test]
        [Author("Pascal")]
        [Description("Verifieert de toepassing van de Center alignment optie")]
        public void WhenSetAlignmentCenter_ThenReturnSKDocumentWithGivenAlignment()
        {
            //Arrange
            var expectedResult = new SKPaint
            {
                TextAlign = SKTextAlign.Center
            };

            //Act
            text.SetAlignment(Alignment.Center);

            //Assert
            Assert.AreEqual(text.Styling.TextAlign, expectedResult.TextAlign);
        }

        [Test]
        [Author("Pascal")]
        [Description("Verifieert de toepassing van de Right alignment optie")]
        public void WhenSetAlignmentRight_ThenReturnSKDocumentWithGivenAlignment()
        {
            //Arrange
            var expectedResult = new SKPaint
            {
                TextAlign = SKTextAlign.Right
            };

            //Act
            text.SetAlignment(Alignment.Right);

            //Assert
            Assert.AreEqual(text.Styling.TextAlign, expectedResult.TextAlign);
        }

        [Test]
        [Author("Pascal")]
        [Description("Verifieert een foutmelding bij het kiezen van een verkeerd font")]
        public void WhenSetFontWrong_ThenThrowException()
        {
            //Assert
            Assert.Throws<ArgumentException>(() =>
                //Act
                text.SetFont("wrongFont")
            );
        }

        [Test]
        [Author("Pascal")]
        [Description("Verifieert dat methode draw in text alles tekent, gegeven de gewenste opties")]
        public void WhenDrawIsCalled_ThenAddGivenFeaturesWihoutThrowing()
        {
            //Arrange
            var canvas = new SKCanvas(new SKBitmap(800, 800));
            var page = new Page(canvas, 72);

            //Assert
            Assert.DoesNotThrow(() =>
                //Act
                page.AddHeader((header =>
                        {
                            header.AddText("hello world", text =>
                            {
                                text.SetBold()
                                    .SetStrikethrough()
                                    .SetItalics()
                                    .SetUnderline();
                            });
                        }
                    )));
        }

        // [Test]
        // [Author("Pascal")]
        // [Description("Verifieert dat tekst onderelkaar wordt geplaatst nadat het twee keer wordt aangeroepen")]
        // public void WhenAddTextIsCalledTwice_ThenDrawTextUnderEachOther()
        // {
        //     //Arrange
        //     var canvas = new SKCanvas(new SKBitmap(800, 800));
        //     var page = new Page(canvas, 72);
        //
        //     //Act
        //     page.Header.AddText("hello world", text => { });
        //     page.Render();
        //     var result1 = page.currentVerticalPosition;
        //
        //     page.Header.AddText("hello world", text => { });
        //     page.Render();
        //     var result2 = page.currentVerticalPosition;
        //
        //     //Assert
        //     Assert.Less(result1, result2);
        // }
        
        [Test]
        [Author("Frej")]
        [Description("Verifies that text is placed under each other when AddText is called twice")]
        public void WhenAddTextIsCalledTwice_ThenDrawTextUnderEachOther_2()
        {
            // Arrange
            var canvas = new SKCanvas(new SKBitmap(800, 800));
            var page = new Page(canvas, 72);

            // Act
            page.AddHeader(header =>
            {
                header.AddText("hello world", text => { });
            });
            page.Render();
            var result1 = page.currentVerticalPosition;
            
            page.AddHeader(header =>
            {
                header.AddText("hello world", text => { });
            });
            page.Render();
            var result2 = page.currentVerticalPosition;
            
            Assert.Less(result1, result2);
        }

        

        [Test]
        [Author("Frej Keyser")]
        [Description("Verifieert dat tekst die te groot voor de pagina is een exception gooit")]
        public void WhenTextIsTooBigForGivenPage_ThenThrowException_2()
        {
            // Arrange
            var canvas = new SKCanvas(new SKBitmap(800, 800));
            var page = new Page(canvas, 72);

            page.AddHeader(header =>
            {
                header.AddText("hello world", text => { text.SetTextSize(2000); });
            });

            // Act & Assert
            Assert.Throws<ArgumentException>(() => page.Render());
        }


        [Test]
        [Author("Pascal")]
        [Description("Verifieert dat lorem ipsum placeholder een tekst teruggeeft")]
        public void WhenLoremIpsumIsCalled_ThenReturnText()
        {
            //Arrange
            var canvas = new SKCanvas(new SKBitmap(800, 800));
            var page = new Page(canvas, 72);

            //Act
            page.AddHeader(Header => { Header.AddText(Placeholders.LoremIpsum, text => { }); });
            page.Render();

            //Assert
            Assert.NotZero(page.currentVerticalPosition);
        }


        [Test]
        [Author("Pascal")]
        [Description("Verifieert dat lege colors optie een exception gooit")]
        public void WhenColorIsEmpty_ThenThrowException()
        {
            //Assert
            Assert.Throws<ArgumentException>(() =>
                  //Act
                  Colors.ToSKColor("")
            );
        }

        [Test]
        [Author("Pascal")]
        [Description("Verifieert dat ongeldige hexcode een exception gooit")]
        public void WhenColorIsInvalid_ThenThrowException()
        {
            //Assert
            Assert.Throws<ArgumentException>(() =>
                //Act
                Colors.ToSKColor("invalid")
            );
        }
        
        [Test]
        public void IntegratieTest()
        {
            PDForge.Create()
                .AddPage(pageBuilder =>
                {
                    pageBuilder.AddHeader(header =>
                    {
                        header.AddText(Placeholders.LoremIpsum,
                            textBuilder => { textBuilder.SetItalics().SetUnderline().SetStrikethrough(); }
                        );
                            header.AddText(Placeholders.LoremIpsum,
                                builder => { builder.SetItalics().SetUnderline().SetStrikethrough(); })
                            ;
                            header.AddText(Placeholders.LoremIpsum,
                                builder => { builder.SetItalics().SetUnderline().SetStrikethrough().SetTextColor(Colors.Blue.Accent1).SetTextSize(14); })
                            ;
                    });
                })
                .GeneratePDF()
                ;
            ;

        }
    }
}



