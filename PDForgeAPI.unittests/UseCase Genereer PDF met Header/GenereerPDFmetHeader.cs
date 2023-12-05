using FluentAssertions;
using NUnit.Framework;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document;
using SkiaSharp;
using PDForgeAPI.Document.Pages.Components;
using System.Security.Cryptography;

namespace PDForgeAPI.UseCase_Genereer_PDF_met_Header
{
    public class GenereerPDFmetHeader
    {


        Action<IHeaderBuilder> headerAction;


        [SetUp]
        public void SetUp()
        {

        }

        [Test]
        [Author("Can")]
        [Description("Unittest: 1. De ontwikkelaar geeft aan een header toe te willen voegen.")]
        public void WhenSetDefaultHeaderisCalled_ThenReturnLambdaContent()
        {
            // Arrange
            Action<IHeaderBuilder> headerActions = header => header.AddText("Default Header", text => { }
            ).SetMargins(1, Unit.INCH);

            //Act
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions);


            // Assert
            Assert.AreEqual(result.header, headerActions);

        }


         [Test]
         [Author("Can")]
         [Description("Alternatief scenario: [Geen header aangegeven]")]
         public void WhenSetDefaultHeaderisNotCalled_ThenThrowNoException()
            {
            //Test eigenlijk niks, maar is wel een alternatief scenario

            }


        [Test]
        [Author("Can")]
        [Description("Unittest: 2. De ontwikkelaar geeft de gewenste margins aan.")]
        public void WhenSetHeaderMarginsIsCalled_ThenReturn()
        {
            //Arrange
            Action<IHeaderBuilder> headerActions = header => header.AddText("Default Header", text => { }
            ).SetMargins(2, Unit.INCH);

            //Act
            var margin = 2 * 72f;
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions);

            //Assert
            var testHeader = new Header();
            result.header(testHeader);


            Assert.AreEqual(margin, testHeader.margin);
   
        }


        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Geen marges aangegeven]")]
        public void WhenSetHeaderMarginsIsNotCalled_ThenUseDefaultMargins()
        {
            //Arrange
            Action<IHeaderBuilder> headerActions = header => header.AddText("Default Header", text => { }
            );

            //Act
            var margin = 2 * 72f;
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions);

            //Assert
            var testHeader = new Header();
            result.header(testHeader);

            Assert.AreEqual(margin, testHeader.margin);

        }

        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Margin te groot]")]
        public void WhenSetHeaderMarginsIsCalledWithTooLargeMargins_ThenThrowException()
        {
            //Arrange
            Action<IHeaderBuilder> headerActions = header => header.AddText("Default Header", text => { }
            ).SetMargins(1000000000, Unit.INCH);

            //Act
            var margin = 2 * 72f;
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions);

            //Assert
            var testHeader = new Header();
            result.header(testHeader);

            Assert.Throws<ArgumentException>(() =>
            {

                PDForge.Create()
                .SetDefaultHeader(headerActions)
                .AddPage((Action) =>
                {

                });
            });

        }

        /////////////////////////////////////////////////////////////////////////////////
        [Test]
        [Author("Can")]
        [Description("Unittest: 3. De ontwikkelaar geeft aan een image toe te willen voegen aan de header.")]
        public void WhenAddImageIsCalled_ThenReturnHeaderWithImage()
        {
            // Arrange
            Action<IHeaderBuilder> headerActions = header => header.AddText("Default Header", text => { }
            )
            .AddImage(SKImage.FromEncodedData("image.png"), image => { }
                       )
            .SetMargins(1, Unit.INCH);

            //Act
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions);

            var testHeader = new Header();
            result.header(testHeader);

            // Assert
            Assert.AreEqual(headerActions,testHeader);
            
        }


        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Header image te groot]")]
        public void WhenAddImageIsCalledWithTooLargeSize_ThenThrowException()
        {
            
        }

        /////////////////////////////////////////////////////////////////////////////////
        [Test]
        [Author("Can")]
        [Description("Unittest: 4. De ontwikkelaar geeft aan tekst toe te willen voegen aan de header.")]
        public void WhenAddTextIsCalled_ThenReturnSKDocumentWithAddedText()
        {
            //Arrange
            Action<IHeaderBuilder> headerActions = header => header.AddText("Default Header", text => { }
                  );

            var testHeader = new Header();
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions);

            //Assert
            Assert.DoesNotThrow(() =>
            //Act

            result.header(testHeader)
            );
        }

        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Header tekst te groot]")]
        public void WhenAddTextIsCalledWithTooLargeText_ThenThrowException()
        {
            //Arrange
            Action<IHeaderBuilder> headerActions = header => header.AddText("Default Header", text => { text.SetTextSize(2000); }
                  );

            var testHeader = new Header();
            var result = (PDF)PDForge.Create()
                .SetDefaultHeader(headerActions);

            //Assert
            Assert.Throws<ArgumentException>(() =>
            //Act
                result.header(testHeader)
                );


        }

        /////////////////////////////////////////////////////////////////////////////////
        /*
        [Test]
        [Author("Can")]
        [Description("Unittest: 5. Het systeem slaat de gewenste waardes voor de header op binnen het document.")]*/
        /*See first unit test*/

        /////////////////////////////////////////////////////////////////////////////////
        ///
        [Test]
        [Author("Can")]
        [Description("Unittest: 6. Het systeem bouwt de header met de opgeslagen gewenste eisen.")]
        public void WhenRenderIsCalled_ThenReturnSKDocumentWithRenderedHeader()
        {
            

        }

    

    }
}
