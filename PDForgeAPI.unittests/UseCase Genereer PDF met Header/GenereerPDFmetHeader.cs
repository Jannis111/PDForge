using FluentAssertions;
using NUnit.Framework;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document;
using SkiaSharp;
using PDForgeAPI.Document.Pages.Components;
using System.Security.Cryptography;
using PDForgeAPI.Document.Pages;
using System.ComponentModel;
using PDForgeAPI.Document.Pages.Elements;
using DescriptionAttribute = NUnit.Framework.DescriptionAttribute;
using PDForgeAPI.Utility;

namespace PDForgeAPI.UseCase_Genereer_PDF_met_Header
{
    public class GenereerPDFmetHeader
    {

        Page page;

        [Test]
        [Author("Can")]
        [Description("Unittest: 1. De ontwikkelaar geeft aan een header toe te willen voegen.")]
        public void WhenSetDefaultHeaderisCalled_ThenReturnLambdaContent()
        {
            // Arrange
            Action<IHeaderBuilder> headerActions = header =>
            header.SetMargins(1, Unit.INCH);


            //Act
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions);


            // Assert
            Assert.IsNotNull(result.header);
        }


        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Geen header aangegeven]")]
        public void WhenSetDefaultHeaderisNotCalled_ThenThrowNoException()
        {
            //Test eigenlijk niks, maar is wel een alternatief scenario
            Assert.DoesNotThrow(() =>
            //Act
            PDForge
                .Create()
                //.SetDefaultHeader(headerActions)
                .AddPage((page) => { })
                .GeneratePDF()
            );
        }


        [Test]
        [Author("Can")]
        [Description("Unittest: 2. De ontwikkelaar geeft de gewenste margins aan.")]
        public void WhenSetHeaderMarginsIsCalled_ThenReturnNewCurrentVerticalPosition()
        {
            //Arrange
            //Action<IHeaderBuilder> headerActions = header => 
            //header.AddText("Default Header", text => { })
            //.SetMargins(4, Unit.INCH);

            //Arrange Act
            var CurrentVPos = 4 * 72f;
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions =>
                            headerActions
                            .SetMargins(4, Unit.INCH))
                .AddPage((page) => { });

            //Assert
            var testHeader = new Header();

            result.header(testHeader);

            Assert.AreEqual(CurrentVPos, testHeader.margin);

        }


        [Test]
        [Author("Can")]
        //[Description("Alternatief scenario: [Geen marges aangegeven]")]
        public void WhenSetHeaderMarginsIsNotCalled_ThenUseDefaultMargins()
        {
            //Arrange
            // Action<IHeaderBuilder> headerActions = header => header.AddText("Default Header", text => { });

            //Act
            var margin = 2 * 72f;
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions =>
                            headerActions
                            .AddText("Default Header", text => { })
                            );

            //Assert
            var testHeader = new Header();
            result.header(testHeader);

            Assert.AreEqual(margin, testHeader.margin);

        }

        [Test]
        [Author("Can")]
        //[Description("Alternatief scenario: [Margin te groot voor de pagina]")]
        public void WhenSetHeaderMarginsIsCalledWithTooLargeMargins_ThenThrowException()
        {

            //Assert
            Assert.Throws<ArgumentException>(() =>
                      //Act
                      PDForge.Create()
                        .SetDimensions(500, 100, Unit.CM)
                        .SetMargins(5, Unit.CM)
                        .SetDefaultHeader(headerActions =>
                            headerActions
                            .SetMargins(1000000000000, Unit.INCH))
                        .AddPage((page) => { })
                        .GeneratePDF()
                        );

        }


        [Test]
        [Author("Can")]
        //[Description("Unittest: 3. De ontwikkelaar geeft aan een image toe te willen voegen aan de header.")]
        public void WhenAddImageIsCalled_ThenReturnHeaderWithImage()
        {
            /* in afwachting van de implementatie van de image*/


        }


        [Test]
        [Author("Can")]
        //[Description("Unittest: 4. De ontwikkelaar geeft aan tekst toe te willen voegen aan de header.")]
        public void WhenAddTextIsCalled_ThenReturnHeaderWithAddedText()
        {

            //Act Assert
            Assert.DoesNotThrow(() => {
                PDForge.Create()
                .SetDimensions(500, 100, Unit.CM)
                .SetMargins(5, Unit.CM)
                .SetDefaultHeader(headerActions =>
                            headerActions
                            .SetMargins(4, Unit.INCH)
                            .AddText("Default Header", text =>
                            {
                                text.SetTextSize(12)
                                .SetFont(Fonts.TimesNewRoman)
                                .SetTextColor(Colors.Black)
                                .SetAlignment(Alignment.Center);
                            })
                            )

                .AddPage((page) =>
                {
                })
                .GeneratePDF();

            });
        }

        /*
        [Test]
        [Author("Can")]
        //[Description("Unittest: 6. Het systeem bouwt de header met de opgeslagen gewenste eisen.")]
        public void WhenRenderIsCalled_ThenReturnSKDocumentWithRenderedHeader()
        {
            // Arrange
            

            //Act
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions);

            //Assert
            Assert.AreEqual(result.header, headerActions);
            Assert.DoesNotThrow(() =>
            //Act
            PDForge
                .Create()
                .SetDefaultHeader(headerActions)
                .AddPage((page) => { })
                .GeneratePDF()
            );

        }
        */

        [Test]
        public void headerTest()
        {
            PDForge.Create()
                .SetDocumentName("header test")
                .SetDefaultHeader(header =>
                {
                    header.SetMargins(4, Unit.INCH)
                        .AddText("HELLO WORLD!", text =>
                        {
                            text.SetTextSize(30)
                            .SetFont(Fonts.TimesNewRoman)
                            .SetBold()
                            .SetTextColor(Colors.Black)
                            .SetAlignment(Alignment.Center);
                        });
                })
                .AddPage(page => {
                    page.AddBody(body =>
                    {
                        body.AddText("BODY TEXT", text =>
                        {
                            text.SetTextSize(30)
                            .SetFont(Fonts.TimesNewRoman)
                            .SetBold()
                            .SetTextColor(Colors.Black)
                            .SetAlignment(Alignment.Center);
                        });
                    });
                })
                .GeneratePDF();                   
        }
    }
}
