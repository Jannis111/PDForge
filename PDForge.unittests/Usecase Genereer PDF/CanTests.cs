using NUnit.Framework;
using PDForge;
using SkiaSharp;
using FluentAssertions;
using PDForge.Document;
using PDForge.Document.Page;

namespace PDForge.unittests.Usecase_Genereer_PDF;

public class CanTests
{

    [Test]
    [Author("Can")]
    [Description("De ontwikkelaar geeft aan een nieuwe pagina toe te willen voegen aan het bestand")]
    public void WhenSetDimensionsIsCalled_ThenReturnSKDocumentWithGivenDimensions()
    {
        //Arrange
        var defaultname = "untitled";
        var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
        var width = 500; //doe dit keer 72
        var height = 100; //idem
        var expectedResult = SKDocument.CreatePdf(defaultPath)
            .BeginPage(width, height);

        //Act
        var result = (PDF)PDForge.Create()
                            .SetDimensions(width, height, Unit.CM); //Verander unit naar INCH
        //Assert
        Assert.AreEqual(expectedResult, result); 
        //verander naar: (result.document).Should().BeEquivalentTo(expectedResult);

    }

    [Test]
    [Author("Can")]
    [Description("Alternatief scenario: Geen afmetingen aangegeven")]
    public void WhenSetDimensionsIsNotCalled_ThenReturnSKDocumentWithDefaultDimensions()
    {
        //Arrange
        var defaultname = "untitled";
        var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
        var defaultWitdh = 595.44;
        var defaultHeight = 941.68;
        var expectedResult = SKDocument.CreatePdf(defaultPath)
                                        .BeginPage((float)defaultWitdh, (float)defaultHeight);

        //Act
        var result = (PDF)PDForge.Create();

        //Assert
        Assert.AreEqual(expectedResult, result);
        //verander naar: (result.document).Should().BeEquivalentTo(expectedResult);

    }

    [Test]
    [Author("Can")]
    [Description("De ontwikkelaar geeft aan een nieuwe pagina toe te willen voegen aan het bestand")]
    public void WhenAddPageIsCalled_ThenReturnSKDocumentWithAddedPage()
    {
        //Arrange
        var defaultname = "untitled";
        var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
        var width = 500; 
        var height = 100; 
        var expectedResult = SKDocument.CreatePdf(defaultPath)
                                        .BeginPage(width, height); //width*72, height*72
                                        
        //Act
        var result = (PDF)PDForge.Create()
            .SetDimensions(width, height, Unit.CM) //Verander naar Unit.INCH
            .SetMargins(5, Unit.CM) //haal deze line weg
            .AddPage((Action) => { });

        //Assert
        //(result.document).Should().BeEquivalentTo(expectedResult);
    }

    [Test]
    [Author("Can")]
    [Description("Alternatief scenario: Geen pagina's aangegeven")]
    public  void WhenGenerateIsCalledWithoutPage_ThenThrowException(){
        // when there is no page added throw an exception
        //Arrange
        var defaultname = "untitled";
        var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");
        var width = 500;
        var height = 100;
        var expectedResult = SKDocument.CreatePdf(defaultPath)
                                        .BeginPage(width, height);

        //Act
        var result = PDForge.Create()
            .SetDimensions(width, height, Unit.CM)
            .SetMargins(5, Unit.CM)
            .GeneratePDF();

        //Assert
        Assert.Throws<Exception>(() => { });

        //suggesties voor test te veranderen:
        /*
        Assert.Throws<Exception>(() => PDForge.Create()
                   .SetDimensions(width, height, Unit.CM)
                   .SetMargins(5, Unit.CM)
                   .GeneratePDF());
        */
    }

}