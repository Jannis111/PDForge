using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Elements;

namespace PDForgeAPI.Usecase_Genereer_PDF_met_Footer;

public class GenereerPDFmetFooter
{
    [Test]
    [Author("Can")]
    [Description("1. De ontwikkelaar geeft aan een footer toe te willen voegen.")]
    public void WhenSetDefaultFooterisCalled_ThenReturnLambdaContent()
    {
        //Arrange
        Action<IFooterBuilder> footer = footer =>
            footer.SetMargins(1, Unit.INCH);
        //Act
        var result = (PDF)PDForge.Create()
            .SetDefaultFooter(footer);
        //Assert
        Assert.AreEqual(footer, result.footer);

    }

    [Test]
    [Author("Can")]
    [Description("Alternatief scenario: [Geen footer aangegeven]:")]
    public void WhenSetDefaultFooterisNotCalled__ThenThrowNoException()
    {
        //Assert Act
        Assert.DoesNotThrow(() => 
            PDForge.Create()
                    .AddPage((page) => { })
                    .GeneratePDF());
    }
    
    [Test]
    [Author("Can")]
    [Description("De ontwikkelaar geeft de gewenste margins aan.")]
    public void WhenSetMarginsisCalled_ThenReturnNewMargin()
    {
        //Arrange 
        var margin = 4;
        var expectedMargin = 4 * 72f;
        
        //Act
        var result = (PDF)PDForge.Create()
                                 .SetDefaultFooter(footer =>
                                        footer.SetMargins(margin, Unit.INCH));
        
        var testFooter = new Footer();
        result.footer(testFooter);

        //Assert
        Assert.AreEqual(expectedMargin, testFooter.margin);
    }
    
    [Test]
    [Author("Can")]
    [Description("Alternatief scenario: [Geen margins aangegeven]")]
    public void WhenSetMarginsisNotCalled_ThenUseDefaultMargins()
    {
        //Arrange
        var margin = 0.5 * 72f;

        //Act
        var result = (PDF)PDForge.Create()
            .SetDefaultFooter(footer =>
            {
                .AddText("Test", text => { });
            });

        var testFooter = new Footer();
        result.footer(testFooter);

        //Assert
        Assert.AreEqual(margin, testFooter.margin);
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
                  PDForge.Create()
                    .SetDimensions(20, 10, Unit.CM)
                    .SetMargins(2, Unit.CM)
                    .SetDefaultHeader(headerActions =>
                        headerActions
                        .SetMargins(tooLargeMargin, Unit.INCH))
                    .AddPage((page) => { })
                    .GeneratePDF()
                    );
    }

    [Test]
    [Author("Pascal")]
    [Description("De ontwikkelaar geeft aan paginanummering toe te willen voegen.")]
    public void WhenAddPageNumberingisCalled_ThenReturnFooterWithPageNumbers()
    {
        //Arrange
        var pageNr = 10;
        var footer = new Footer(pageNr);
        var style = Style.OnlyNumber;

        //Act
        footer.AddPageNumbering(style, text => { });

        //Assert
        Assert.IsTrue(footer.elements.Exists(element => element.GetType() == typeof(PageNumber)));
        Assert.AreEqual(footer.elements.First(element => element.GetType() == typeof(PageNumber)).pageNr, pageNr);
    }

    [Test]
    [Author("Pascal")]
    [Description("Alternatief scenario: [De ontwikkelaar geeft aan geen paginanummering toe te willen voegen]")]
    public void WhenAddPageNumberingisNotCalled_ThenReturnFooterWithoutPageNumbers()
    {
        //Arrange 
        var footer = new Footer(1);

        //Assert
        Assert.IsFalse(footer.elements.Exists(element => element.GetType() == typeof(PageNumber)));
    }

    [Test]
    [Author("Pascal")]
    [Description("De ontwikkelaar geeft aan de gewenste elementen toe te voegen")]
    public void WhenAddElementIsCalled_ReturnFooterWithAddedElement()
    {
        //Arrange
        var text = "test";
        var footer = new Footer(1);

        //Act
        footer.AddText(text, text => { });

        //Assert
        Assert.IsTrue(footer.elements.Exists(element => element.GetType() == typeof(Text)));
        
        var footerText = (Text)footer.elements.First(element => element.GetType() == typeof(Text));
        Assert.AreEqual(footerText.content, text);
    }



    [Test]
    [Author("Pascal")]
    [Description("Alternatief scenario: [Geen elementen] ")]
    public void WhenAddElementIsNotCalled_ReturnFooterWithoutAddedElement()
    {
        //Arrange
        var footer = new Footer(1);

        //Assert
        Assert.IsFalse(footer.elements.Exists(element => element.GetType() == typeof(Text)));
    }
}