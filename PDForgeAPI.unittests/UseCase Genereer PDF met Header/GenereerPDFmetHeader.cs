using FluentAssertions;
using NUnit.Framework;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document;
using SkiaSharp;
using PDForgeAPI.Document.Pages.Components;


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

            Action<IHeaderBuilder> headerActions = header => header.AddText("Default Header", text => { }
            ).SetMargin(1);

            // Arrange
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
  

            }
/////////////////////////////////////////////////////////////////////////////////

        [Test]
        [Author("Can")]
        [Description("Unittest: 2. De ontwikkelaar geeft de gewenste margins aan.")]
        public void WhenSetHeaderMarginsIsCalled_ThenReturn()
        {
   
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
            /*
            //Arrange
            Action<Header> headerActions = header =>
                header.AddText("Header Text", text => { });

            //Assert
            var margin = 100;
            Assert.Throws<ArgumentException>(() =>
            //Act
            headerActions.SetMargin(margin)
        );*/

            // Arrange
            Action<Header> headerActions = header =>
                header.AddText("Header Text", text => { });

            var pdfGenerator = new PDF();
            var methodChain = new MethodChain();

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                methodChain.Capture(() => headerActions.SetMargin(100))
            );
        }

        /////////////////////////////////////////////////////////////////////////////////
        [Test]
        [Author("Can")]
        [Description("Unittest: 3. De ontwikkelaar geeft aan een image toe te willen voegen aan de header.")]
        public void WhenAddImageIsCalled_ThenReturnHeaderWithImage()
        {
            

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
        ///
        [Test]
        [Author("Can")]
        [Description("Unittest: 6. Het systeem bouwt de header met de opgeslagen gewenste eisen.")]
        public void WhenRenderIsCalled_ThenReturnSKDocumentWithRenderedHeader()
        {
            

        }

    

    }
}
