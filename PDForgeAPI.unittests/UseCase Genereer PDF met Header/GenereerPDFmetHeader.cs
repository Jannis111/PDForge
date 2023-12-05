using FluentAssertions;
using NUnit.Framework;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Elements;
using SkiaSharp;
using NSubstitute;
using PDForgeAPI.Document.Pages.Components;

namespace PDForgeAPI.UseCase_Genereer_PDF_met_Header
{
    public class GenereerPDFmetHeader
    {
        /*
        private static Action<ElementContainer> defaultHeaderConfig;
        private Text text;
        private Image image;
        private Page page;
        */
        private SKCanvas MockCanvas;

        

        [SetUp]
        public void SetUp()
        {

            MockCanvas = Substitute.For<SKCanvas>();
            /*
            Page page = new Page(MockCanvas, 72);
            Text text = new Text("hello world");*/
        }

        [Test]
        [Author("Can")]
        [Description("Unittest: 1. De ontwikkelaar geeft aan een header toe te willen voegen.")]
        public void WhenSetDefaultHeaderisCalled_ThenReturnLambdaContent()
        {
            /*
            Action<Header> headerActions = header => header.AddText("Default Header", text => { }
            ).SetMargin(1);

            // Arrange
            var result = (PDF)PDForge.Create();

            result.SetDefaultHeader(headerActions);

            
            // Assert
            Assert.Equals(result.defaultHeaderConfig, headerActions);*/

            // Arrange
            Action<Header> headerActions = header => header.AddText("Default Header", text => { })
                .SetMargin(1);

            var pdfGenerator = new PDF();
            var methodChain = new MethodChain();

            // Act
            methodChain.Capture(() => pdfGenerator.SetDefaultHeader(headerActions));
            methodChain.Execute(pdfGenerator);

            // Assert
            Assert.AreEqual(pdfGenerator.defaultHeaderConfig, headerActions);

        }

  

        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Geen header aangegeven]")]
        public void WhenSetDefaultHeaderisNotCalled_ThenThrowNoException()
        {
            /*
            // Arrange
            var pdfForge = PDForge.Create();

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                pdfForge.GeneratePDF();
            });*/

            // Arrange
            var pdfGenerator = new PDF();
            var methodChain = new MethodChain();

            // Act & Assert
            Assert.DoesNotThrow(() =>
            {
                pdfGenerator.GeneratePDF();
            });

        }
        /////////////////////////////////////////////////////////////////////////////////
        
        [Test]
        [Author("Can")]
        [Description("Unittest: 2. De ontwikkelaar geeft de gewenste margins aan.")]
        public void WhenSetHeaderMarginsIsCalled_ThenReturn()
        {
            /*
            // Arrange
            Action<Header> headerActions = header =>
                header.SetMargin(2).AddText("Header Text", text => {  });

            var result = (PDF)PDForge.Create();

            // Act
            result.SetDefaultHeader(headerActions);

            // Assert
            result.defaultHeaderConfig.Should().NotBeNull();
            result.defaultHeaderConfig.Should().BeEquivalentTo(headerActions);
            */

            // Arrange
            Action<Header> headerActions = header =>
                header.SetMargin(2).AddText("Header Text", text => { });

            var pdfGenerator = new PDF();
            var methodChain = new MethodChain();

            // Act
            methodChain.Capture(() => pdfGenerator.SetDefaultHeader(headerActions));
            methodChain.Execute(pdfGenerator);

            // Assert
            pdfGenerator.defaultHeaderConfig.Should().NotBeNull();
            pdfGenerator.defaultHeaderConfig.Should().BeEquivalentTo(headerActions);
        }


        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Geen marges aangegeven]")]
        public void WhenSetHeaderMarginsIsNotCalled_ThenUseDefaultMargins()
        {
            /*
            // Arrange
            float expectedDefaultMargin = 1; 

            Action<Header> headerActions = header =>
                header.AddText("Header Text", text => { });

            var result = (PDF)PDForge.Create();
                //Insert headerActions withoud .setMargin()

            //Assert
            Assert.Equals(result.defaultHeaderConfig.Margin, expectedDefaultMargin);
            */

            // Arrange
            float expectedDefaultMargin = 1;

            Action<Header> headerActions = header =>
                header.AddText("Header Text", text => { });

            var pdfGenerator = new PDF();
            var methodChain = new MethodChain();

            // Act
            methodChain.Capture(() => pdfGenerator.SetDefaultHeader(headerActions));
            methodChain.Execute(pdfGenerator);

            // Assert
            pdfGenerator.defaultHeaderConfig.Margin.Should().Be(expectedDefaultMargin);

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
            /*
            // Arrange
            var expectedImage = Substitute.For<SKImage>();
            Action<Header> headerActions = header =>
                header.AddImage(expectedImage, imageBuilder => { });

            var result = (PDF)PDForge.Create();

            // Act
            result.SetDefaultHeader(headerActions);

            // Assert
            result.defaultHeaderConfig.Should().NotBeNull();
            result.defaultHeaderConfig.Should().BeEquivalentTo(headerActions);*/

            // Arrange
            var expectedImage = Substitute.For<SKImage>();
            Action<Header> headerActions = header =>
                header.AddImage(expectedImage, imageBuilder => { });

            var pdfGenerator = new PDF();
            var methodChain = new MethodChain();

            // Act
            methodChain.Capture(() => pdfGenerator.SetDefaultHeader(headerActions));
            methodChain.Execute(pdfGenerator);

            // Assert
            pdfGenerator.defaultHeaderConfig.Should().NotBeNull();
            pdfGenerator.defaultHeaderConfig.Should().BeEquivalentTo(headerActions);

        }


        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Header image te groot]")]
        public void WhenAddImageIsCalledWithTooLargeSize_ThenThrowException()
        {
            /*
            // Arrange
            var tooLargeImage = Substitute.For<SKImage>();
            Action<Header> headerActions = header =>
                header.AddImage(tooLargeImage, imageBuilder =>
                {
                    // configure the image (optional)
                });

            var result = (PDF)PDForge.Create();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => result.SetDefaultHeader(headerActions));
            */

            // Arrange
            var tooLargeImage = Substitute.For<SKImage>();
            Action<Header> headerActions = header =>
                header.AddImage(tooLargeImage, imageBuilder =>
                {
                    // configure the image (optional)
                });

            var pdfGenerator = new PDF();
            var methodChain = new MethodChain();

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                methodChain.Capture(() => pdfGenerator.SetDefaultHeader(headerActions))
            );
        }

        /////////////////////////////////////////////////////////////////////////////////
        [Test]
        [Author("Can")]
        [Description("Unittest: 4. De ontwikkelaar geeft aan tekst toe te willen voegen aan de header.")]
        public void WhenAddTextIsCalled_ThenReturnSKDocumentWithAddedText()
        {
            /*
            // Arrange
            const string expectedHeaderText = "Header Text";
            Action<Header> headerActions = header =>
                header.AddText(expectedHeaderText, textBuilder =>
                {
                    // configure the text (optional)
                });

            var result = (PDF)PDForge.Create();

            // Act
            result.SetDefaultHeader(headerActions);

            // Assert
            result.defaultHeaderConfig.Should().NotBeNull();
            Assert.AreEqual(result.defaultHeaderConfig,headerActions);
            */

            // Arrange
            const string expectedHeaderText = "Header Text";
            Action<Header> headerActions = header =>
                header.AddText(expectedHeaderText, textBuilder =>
                {
                    // configure the text (optional)
                });

            var pdfGenerator = new PDF();
            var methodChain = new MethodChain();

            // Act
            methodChain.Capture(() => pdfGenerator.SetDefaultHeader(headerActions));
            methodChain.Execute(pdfGenerator);

            // Assert
            pdfGenerator.defaultHeaderConfig.Should().NotBeNull();
            Assert.AreEqual(pdfGenerator.defaultHeaderConfig, headerActions);
        }

        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Header tekst te groot]")]
        public void WhenAddTextIsCalledWithTooLargeText_ThenThrowException()
        {
            /*
            // Arrange
            const string tooLargeHeaderText = "This is an excessively large header text that exceeds the allowed size.";
            Action<Header> headerActions = header =>
                header.AddText(tooLargeHeaderText, textBuilder =>
                {
                    // configure the text (optional)
                });

            var result = (PDF)PDForge.Create();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => result.SetDefaultHeader(headerActions));
            */
            // Arrange
            const string tooLargeHeaderText = "This is an excessively large header text that exceeds the allowed size.";
            Action<Header> headerActions = header =>
                header.AddText(tooLargeHeaderText, textBuilder =>
                {
                    // configure the text (optional)
                });

            var pdfGenerator = new PDF();
            var methodChain = new MethodChain();

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                methodChain.Capture(() => pdfGenerator.SetDefaultHeader(headerActions))
            );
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
            // Arrange
            const string expectedHeaderText = "Rendered Header";
            var expectedImage = Substitute.For<SKImage>();
            Action<Header> headerActions = header =>
            {
                header.AddText(expectedHeaderText, textBuilder =>
                {
                    // configure the text (optional)
                });

                header.AddImage(expectedImage, imageBuilder =>
                {
                    // configure the image (optional)
                });
            };

            var result = (PDF)PDForge.Create();
            result.SetDefaultHeader(headerActions);

            // Act
            result.AddPage(pageBuilder => pageBuilder.AddHeader(header => headerActions(header)));

            // Assert
            // You may want to assert based on the specific behavior of your implementation
            // For example, check if the SKDocument is rendered as expected after calling GeneratePDF
            Assert.DoesNotThrow(() => result.GeneratePDF());
        }
    }
