using NSubstitute;
using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.UseCase_Genereer_PDF_met_Header
{
    public class GenereerPDFmetHeader
    {
        PDF pdf;
        SKDocument document;

        [SetUp]
        public void Setup()
        {
            var creator = Substitute.For<IDocumentCreator>();
            document = SKDocument.CreatePdf("tempTestFile.pdf");
            creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);

            pdf = new PDF();
            pdf.documentCreator = creator;
        }

        [TearDown]
        public void TearDown()
        {
            document.Close();
            document.Dispose();

            pdf = null;
            File.Delete("tempTestFile.pdf");
        }

        [Test]
        [Author("Can")]
        [Description("Unittest: 1. De ontwikkelaar geeft aan een header toe te willen voegen.")]
        public void WhenSetDefaultHeaderisCalled_ThenReturnLambdaContent()
        {
            // Arrange
            Action<IHeaderBuilder> headerActions = header =>
            header.SetMargins(1, Unit.INCH);


            //Act
            var result = (PDF)pdf
                .SetDefaultHeader(headerActions);


            // Assert
            Assert.IsNotNull(result.header);
        }


        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Geen header aangegeven]")]
        public void WhenSetDefaultHeaderisNotCalled_ThenThrowNoException()
        {
            Assert.DoesNotThrow(() =>
            //Act
            pdf
                .AddPage((page) => { })
            );
        }


        [Test]
        [Author("Can")]
        [Description("Unittest: 2. De ontwikkelaar geeft de gewenste margins aan.")]
        public void WhenSetHeaderMarginsIsCalled_ThenReturnNewCurrentVerticalPosition()
        {

            //Arrange Act
            var CurrentVPos = 4 * 72f;
            var result = (PDF)pdf
                .SetDefaultHeader(headerActions =>
                            headerActions
                            .SetMargins(4, Unit.INCH))
                .AddPage((page) => { });


            var testHeader = new Header();
            result.header(testHeader);

            //Assert
            Assert.AreEqual(CurrentVPos, testHeader.margin);

        }


        [Test]
        [Author("Can")]
        [Description("Alternatief scenario: [Geen marges aangegeven]")]
        public void WhenSetHeaderMarginsIsNotCalled_ThenUseDefaultMargins()
        {

            //Act
            var margin = 0.5 * 72f;
            var result = (PDF)pdf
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
        [Description("Alternatief scenario: [Margin te groot voor de pagina]")]
        public void WhenSetHeaderMarginsIsCalledWithTooLargeMargins_ThenThrowException()
        {

            //Assert
            Assert.Throws<ArgumentException>(() =>
                      //Act
                      pdf
                        .SetDimensions(500, 100, Unit.CM)
                        .SetMargins(5, Unit.CM)
                        .SetDefaultHeader(headerActions =>
                            headerActions
                            .SetMargins(100000, Unit.INCH))
                        .AddPage((page) => { })
                        );

        }


        [Test]
        [Author("Can")]
        [Description("Unittest: 3. De ontwikkelaar geeft aan een image toe te willen voegen aan de header.")]
        public void WhenAddImageIsCalled_ThenReturnHeaderWithImage()
        {
            //Clean up
            File.Delete(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Header-test-image.pdf"));

            //Arrange
            String filePath = Path.Combine(TestContext.CurrentContext.TestDirectory, "UseCase Genereer PDF met Header", "TestImages", "covadis.png");

            //Act Assert
            Assert.DoesNotThrow(() =>
              {
                  pdf
                      .SetDocumentName("Header-test-image")

                      //.SetBackgroundImage(@"C:\Users\zeyne\Downloads\pdf.webp")
                      .SetMargins(1.5f, Unit.CM)

                      .AddPage(page =>
                          {
                              page.AddHeader(header =>
                              {
                                  header
                                      .SetMargins(0.5f, Unit.CM)
                                      .AddTable(table =>
                                      {
                                          table
                                              .SetTableLineColor(Colors.Transparent)
                                              .Row(row =>
                                              {
                                                  row.Column(column =>
                                                      {
                                                          column.SetMaxWidth(3, Unit.INCH)
                                                              .SetBackgroundColor(Colors.Grey.Lighten3)
                                                              .AddText("Header test", text =>
                                                              {
                                                                  text.SetFont("Arial")
                                                                      .SetAlignment(Alignment.Center)
                                                                      .SetTextSize(10)
                                                                      .SetBold();
                                                              })
                                                              .AddText(
                                                                  "This is a test for the header of the document.",
                                                                  text =>
                                                                  {
                                                                      text.SetFont("Arial")
                                                                          .SetAlignment(Alignment.Center)
                                                                          .SetTextSize(6)
                                                                          .SetBold();
                                                                  });
                                                      })
                                                      .Column(column =>
                                                      {
                                                          column.SetBackgroundColor(Colors.Grey.Lighten1)
                                                              .AddImage(filePath,
                                                                  image =>
                                                                  {
                                                                  });
                                                      });
                                              });
                                      });
                              });
                          });

              }
              );
        }


        [Test]
        [Author("Can")]
        [Description("Unittest: 4. De ontwikkelaar geeft aan tekst toe te willen voegen aan de header.")]
        public void WhenAddTextIsCalled_ThenReturnHeaderWithAddedText()
        {

            //Act Assert
            Assert.DoesNotThrow(() =>
            {
                pdf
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

                .AddPage((page) => { });
            });
        }


        [Test]
        [Author("Can")]
        [Description("Unittest: 6. Het systeem bouwt de header met de opgeslagen gewenste eisen.")]
        public void WhenRenderIsCalled_ThenReturnSKDocumentWithRenderedHeader()
        {
            File.Delete(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "header_test.pdf"));

            Assert.DoesNotThrow(() =>
            {
                pdf
                    .SetDocumentName("header test")
                    .SetDefaultHeader(header =>
                    {
                        header.SetMargins(0.5f, Unit.INCH)
                            .AddText("HELLO WORLD!", text =>
                            {
                                text.SetTextSize(30)
                                .SetFont(Fonts.TimesNewRoman)
                                .SetBold()
                                .SetTextColor(Colors.Black)
                                .SetAlignment(Alignment.Center);
                            });
                    })
                    .AddPage(page =>
                    {
                        page
                        .AddBody(body =>
                        {
                            body.AddText("BODY TEXT", text =>
                            {
                                text.SetTextSize(30)
                                .SetFont(Fonts.TimesNewRoman)
                                .SetBold()
                                .SetTextColor(Colors.Red.Medium)
                                .SetAlignment(Alignment.Center);
                            });
                        });
                    });
            });
        }
    }
}
