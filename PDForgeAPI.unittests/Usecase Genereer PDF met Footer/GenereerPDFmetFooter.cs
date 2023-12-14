using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.unittests.Usecase_tekst_toevoegen;
using PDForgeAPI.Utility;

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
        Assert.DoesNotThrow(() => PDForge.Create()
            .AddPage((page) => { })
            .GeneratePDF());
    }
    [Test]
    [Author("Can")]
    [Description("De ontwikkelaar geeft de gewenste margins aan.")]
    public void WhenSetMarginsisCalled_ThenReturnNewMargin()
    {
        //Arrange Act
        var currentMargin = 4 * 72f;
        var result = (PDF)PDForge.Create()
            .SetDefaultFooter(footer =>
                footer.SetMargins(currentMargin, Unit.INCH));
        var testFooter = new Footer();
        result.footer(testFooter);
        
        //Assert
        Assert.AreEqual(currentMargin, testFooter.margin);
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

    }
    [Test]
    [Author("Pascal")]
    [Description("De ontwikkelaar geeft aan pagina nummerering toe te willen voegen.")]
    public void WhenAddPageNumberingisCalled_ThenReturnDocumentwithPageNumbers()
    {

    }
    [Test]
    [Author("Pascal")]
    [Description("Alternatief scenario: [Geen elementen] ")]
    public void WhenAddPageNumberingisNotCalled_ThenThrowException()
    {

    }
}