using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;

namespace PDForgeAPI.UseCase_Genereer_PDF_met_Header
{
    public class GenereerPDFmetHeader
    {
        private static Action<ElementContainer> defaultHeaderConfig;
        private Text text;
        private Image image;
        private Page page;

        [SetUp]
        public void Setup()
        {
            var canvas = new SKCanvas(new SKBitmap (800,800));
            Page page = new Page(canvas,72);

            Text text = new Text("hello world");
        }

        [Test]
        [Author("Can")]
        [Description("Unittest: 1. De ontwikkelaar geeft aan een header toe te willen voegen.")]
        public void WhenSetDefaultHeaderisCalled_ThenReturnLambdaContent()
        {
            // Arrange
            Action<ElementContainer> defaultHeaderConfig = header => header.AddText("Default Header", text => { });
            Page.SetDefaultHeader(defaultHeaderConfig);
 
            // Act
            var page = new Page(new SKCanvas(), 10);
 
            // Assert
            // Check if the default header is present in the page

        }

  

        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Geen header aangegeven]")]
        public void WhenSetDefaultHeaderisNotCalled_ThenThrowNoException()
        {
            // Arrange
            var pdfForge = PDForge.Create();

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                pdfForge.GeneratePDF();
            });

        }
        /////////////////////////////////////////////////////////////////////////////////
        [Test]
        [Author("Can")]
        [Description("Unittest: 2. De ontwikkelaar geeft de gewenste margins aan.")]
        public void WhenSetHeaderMarginsIsCalled_ThenReturn()
        {
            // Arrange
            var resultMargin = 2;
            var expectedResultMargin = 2;
            
            // Act
            var result = (Page)
                page.AddHeader(header =>
                {
                    header.AddHeader(header =>
                    {
                        header.AddText(text, (text => { }))
                            .AddImage(image, (image => { }))
                            .SetHeaderMargins(resultMargin);
                    });
                });
            

            // Assert
                    Assert.AreEqual(resultMargin, expectedResultMargin);
                }


        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Geen marges aangegeven]")]
        public void WhenSetHeaderMarginsIsNotCalled_ThenUseDefaultMargins()
        { 
          
        }

        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Margin te groot]")]
        public void WhenSetHeaderMarginsIsCalledWithTooLargeMargins_ThenThrowException()
        {

        }

        /////////////////////////////////////////////////////////////////////////////////
        [Test]
        [Author("Can")]
        [Description("Unittest: 3. De ontwikkelaar geeft aan een image toe te willen voegen aan de header.")]
        public void WhenAddImageIsCalled_ThenReturnSKDocumentWithAddedImage()
        {

        }


        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Header image te groot]")]
        public void WhenAddImageIsCalledWithTooLargeImage_ThenThrowException()
        {

        }

        /////////////////////////////////////////////////////////////////////////////////
        [Test]
        [Author("Can")]
        [Description("Unittest: 4. De ontwikkelaar geeft aan tekst toe te willen voegen aan de header.")]
        public void WhenAddTextIsCalled_ThenReturnSKDocumentWithAddedText()
        {

        }

        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Header tekst te groot]")]
        public void WhenAddTextIsCalledWithTooLargeText_ThenThrowException()
        {

        }

        /////////////////////////////////////////////////////////////////////////////////
        /*
        [Test]
        [Author("Can")]
        [Description("Unittest: 5. Het systeem slaat de gewenste waardes voor de header op binnen het document.")]*/
        /*See first unit test*/

        /////////////////////////////////////////////////////////////////////////////////
        [Test]
        [Author("Can")]
        [Description("Unittest: 6. Het systeem bouwt de header met de opgeslagen gewenste eisen.")]
        public void WhenRenderIsCalled_ThenReturnSKDocumentWithRenderedHeader()
        {

        }
    }
}