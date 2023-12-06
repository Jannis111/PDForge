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

namespace PDForgeAPI.UseCase_Genereer_PDF_met_Header
{
    public class GenereerPDFmetHeader
    {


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
                .SetDefaultHeader(headerActions =>
                            headerActions
                            .SetMargins(4, Unit.INCH));


            // Assert
            Assert.AreEqual(result.header, headerActions);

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
                            .SetMargins(10000, Unit.INCH));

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
            //Arrange
            var margin = 2;
            //var testHeader = new Header();
            

            //Assert
            Assert.Throws<ArgumentException>(() =>
                       //Act
                       PDForge.Create()
                       .SetMargins(margin, Unit.CM)
                       .SetDefaultHeader(headerActions =>
                            headerActions
                            .SetMargins(10000, Unit.INCH))
                       .AddPage((page) => {
                           
                       })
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
        //[Description("Unittest: 6. Het systeem bouwt de header met de opgeslagen gewenste eisen.")]
        public void WhenRenderIsCalled_ThenReturnSKDocumentWithRenderedHeader()
        {
            // Arrange
            Action<IHeaderBuilder> headerActions = header => 
            header.SetMargins(1, Unit.INCH)
            .element.AddText("Default Header", text => { })
            .Elementcontainer.AddImage("Default Image", image => { })
            ;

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

    }
}
