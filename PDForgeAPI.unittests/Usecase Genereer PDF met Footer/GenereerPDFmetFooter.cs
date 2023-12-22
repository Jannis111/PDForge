

using NSubstitute;
using NUnit.Framework;
using PDForgeAPI.Document.Document;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Document.Pages.Elements.PageNumber;
using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Usecase_Genereer_PDF_met_Footer;

public class GenereerPDFmetFooter
{
    PDF pdfInstance;
    SKDocument document;
    Action<IFooterBuilder> defaultFooterAction;
    Footer footerInstance;


    [SetUp]
    public void SetUp()
    {
        var creator = Substitute.For<IDocumentCreator>();
        document = SKDocument.CreatePdf("tempTestFile.pdf");
        creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);

        pdfInstance = new PDF();
        pdfInstance.documentCreator = creator;

        defaultFooterAction = footer => footer.SetMargins(1, Unit.INCH);
        footerInstance = new Footer(1);
    }

    [TearDown]
    public void TearDown()
    {
        document.Close();
        document.Dispose();

        pdfInstance = null;
        File.Delete("tempTestFile.pdf");
    }

    // Method providing the test cases
    private static IEnumerable<PageNumberStyle> testStyles()
    {
        yield return Style.OnlyNumber;
        yield return Style.RomanNumber;
        yield return Style.NumberWrittenOut;
        yield return Style.OnlyNumberInBrackets;
    }

    [Test]
    [Author("Can")]
    [Description("1. De ontwikkelaar geeft aan een footer toe te willen voegen.")]
    public void WhenSetDefaultFooterisCalled_ThenReturnLambdaContent()
    {
        var result = (PDF)pdfInstance
            .SetDefaultFooter(defaultFooterAction);

        //Assert
        Assert.AreEqual(defaultFooterAction, result.footer);

    }

    [Test]
    [Author("Can")]
    [Description("Alternatief scenario: [Geen footer aangegeven]:")]
    public void WhenSetDefaultFooterisNotCalled_ThenThrowNoException()
    {
        //Assert Act
        Assert.DoesNotThrow(() =>
            pdfInstance
                    .AddPage((page) => { })
                    );
    }

    [Test]
    [Author("Can")]
    [Description("De ontwikkelaar geeft de gewenste margins aan.")]
    public void WhenSetMarginsisCalled_ThenReturnNewMargin()
    {
        //Arrange 
        var margin = 4; //INCH
        var expectedMargin = 4 * 72d;

        //Act
        var result = (PDF)pdfInstance
              .SetDefaultFooter(footer =>
              {
                  footer.SetMargins(margin, Unit.INCH);
              });

        result.footer(footerInstance);

        //Assert
        var resultMargin = footerInstance.upperMargin;
        Assert.AreEqual(expectedMargin, resultMargin);
    }

    [Test]
    [Author("Can")]
    [Description("Alternatief scenario: [Geen margins aangegeven]")]
    public void WhenSetMarginsisNotCalled_ThenUseDefaultMargins()
    {
        //Arrange
        var margin = 0.5 * 72d;

        //Act
        var result = (PDF)pdfInstance
            .SetDefaultFooter(footer =>
            {
                footer.AddText("Test", text => { });
            });

        result.footer(footerInstance);

        //Assert
        Assert.AreEqual(margin, footerInstance.upperMargin);
    }

    [Test]
    [Author("Pascal")]
    [Description("Alternatief scenario: [Margin te groot voor de pagina]")]
    public void WhenSetMarginsIsCalledWithTooLargeMargins_ThenThrowException()
    {
        //Arrange
        var tooLargeMargin = 1000000;

        //Assert
        Assert.Throws<ArgumentException>(() =>
                  //Act
                  pdfInstance
                    .SetDimensions(20, 10, Unit.CM)
                    .SetMargins(2, Unit.CM)
                    .SetDefaultFooter(footerActions =>
                        footerActions
                        .SetMargins(tooLargeMargin, Unit.INCH))
                    .AddPage((page) => { })
                    );
    }

    [Test]
    [TestCaseSource(nameof(testStyles))]
    [Author("Pascal")]
    [Description("De ontwikkelaar geeft aan paginanummering toe te willen voegen.")]
    public void WhenAddPageNumberingisCalled_ThenReturnFooterWithPageNumbers(PageNumberStyle style)
    {
        //Arrange
        var pageNr = 10;
        var testFooter = new Footer(pageNr);

        //Act
        testFooter.AddPageNumbering(style, text => { });

        //Assert
        Assert.IsTrue(testFooter.elements.Exists(element => element.GetType() == typeof(PageNumber)));
        PageNumber pageNumber = (PageNumber)testFooter.elements.First(element => element.GetType() == typeof(PageNumber));
        Assert.AreEqual(pageNumber.pageNr, pageNr);
    }

    [Test]
    [Author("Pascal")]
    [Description("Alternatief scenario: [De ontwikkelaar geeft aan geen paginanummering toe te willen voegen]")]
    public void WhenAddPageNumberingisNotCalled_ThenReturnFooterWithoutPageNumbers()
    {
        //Assert
        Assert.IsFalse(footerInstance.elements.Exists(element => element.GetType() == typeof(PageNumber)));
    }

    [Test]
    [Author("Pascal")]
    [Description("De ontwikkelaar geeft aan de gewenste elementen toe te voegen")]
    public void WhenAddElementIsCalled_ReturnFooterWithAddedElement()
    {
        //Arrange
        var text = "test";

        //Act
        footerInstance.AddText(text, text => { });

        //Assert
        Assert.IsTrue(footerInstance.elements.Exists(element => element.GetType() == typeof(Text)));

        var footerText = (Text)footerInstance.elements.First(element => element.GetType() == typeof(Text));
        Assert.AreEqual(footerText.content, text);
    }



    [Test]
    [Author("Pascal")]
    [Description("Alternatief scenario: [Geen elementen] ")]
    public void WhenAddElementIsNotCalled_ReturnFooterWithoutAddedElement()
    {
        //Assert
        Assert.IsFalse(footerInstance.elements.Exists(element => element.GetType() == typeof(Text)));
    }

    [Test]
    [Author("Can")]
    [Description("Footer Integrataion test")]
    public void WhenRenderIsCalled_ThenReturnSKDocumentWithRenderedHeader()
    {

        File.Delete(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "footer_test.pdf"));

        PDForge.Create()
            .SetDocumentName("footer_test")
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
            .SetDefaultFooter(footer =>
            {
                footer.SetMargins(1f, Unit.INCH)
                    .AddPageNumbering(Style.RomanNumber, text =>
                    {
                        text.SetTextSize(10)
                            .SetFont(Fonts.TimesNewRoman)
                            .SetBold()
                            .SetTextColor(Colors.Black)
                            .SetAlignment(Alignment.Center);
                    })
                    .AddText("Footer text", text =>
                    {
                        text.SetAlignment(Alignment.Center)
                        .SetTextSize(30);
                    });
            })
            .AddPage(page =>
            {
                page
                    .AddBody(body =>
                    {
                        body.AddText(Placeholders.LoremIpsum, text =>
                        {
                            text.SetTextSize(10)
                                .SetFont(Fonts.TimesNewRoman)
                                .SetBold()
                                .SetTextColor(Colors.Red.Medium)
                                .SetAlignment(Alignment.Center);
                        });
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
            })
            .SaveToFilePath(AppDomain.CurrentDomain.BaseDirectory);

    }

    [Test]
    public void bugFixTest() {
        PDForge.Create().
                SetDocumentName("BugFixTest").
                AddPage(page =>
                {
                    /*
                    page.AddBody(body => { 
                        body.AddText("BODY TEXT adadsdasddasdadds adadsdasddasdadds adadsdasddasdadds adadsdasddasdadds adadsdasddasdadds", text =>
                        {
                            text.SetTextSize(30)
                                .SetFont(Fonts.TimesNewRoman)
                                .SetBold()
                                .SetTextColor(Colors.Red.Medium)
                                .SetAlignment(Alignment.Center);
                        });
                    
                    });
                    */
                    page.AddFooter(footer =>
                    {
                        footer.AddPageNumbering(Style.RomanNumber, text =>
                        {
                            text.SetTextSize(30)
                                .SetFont(Fonts.TimesNewRoman)
                                .SetBold()
                                .SetTextColor(Colors.Black)
                                .SetAlignment(Alignment.Center);
                        }).AddImage("C:\\Users\\jan22\\OneDrive\\Bureaublad\\Han\\2e jaar\\2e periode\\OOSE-project\\covadis---pdforge\\PDForgeAPI\\PDForge logo 1.png", image =>
                        {
                            image.SetAlignment(Alignment.Center).SetDpi(300);
                        })
                        /* .AddText("Test test test", text =>
                          {
                          text.SetTextSize(30)
                              .SetFont(Fonts.TimesNewRoman)
                              .SetBold()
                              .SetTextColor(Colors.Black)
                              .SetAlignment(Alignment.Center);
                          })
                        */
                        
                          .AddTable(table =>
                           {
                               table.Row(row =>
                               {
                                   row.Column(column =>
                                   {
                                       column.SetBackgroundColor(Colors.Purple.Accent2)
                                       .AddText(Placeholders.LoremIpsum, text => { });
                                   })
                                   .Column(column =>
                                       {
                                           column.SetBackgroundColor(Colors.Orange.Accent2)
                                           .AddImage("C:\\Users\\jan22\\OneDrive\\Bureaublad\\Han\\2e jaar\\2e periode\\OOSE-project\\covadis---pdforge\\PDForgeAPI\\PDForge logo 1.png", image=> 
                                               { 
                                               image.SetAlignment(Alignment.Center);
                                               });
                                   });
                               }
                               );
                           }
                           );
                        
                    });


                }).AddPage(page => { }).SaveToFilePath(AppDomain.CurrentDomain.BaseDirectory);
    
    }
}