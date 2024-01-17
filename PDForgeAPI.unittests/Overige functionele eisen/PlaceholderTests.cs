
using NSubstitute;
using NUnit.Framework;
using PDForgeAPI.Document.Document;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.unittests.Overige_functionele_eisen;

public class PlaceholderTests
{
    PDF pdfInstance;
    SKDocument document;

    [SetUp]
    public void SetUp()
    {
        var creator = Substitute.For<IDocumentCreator>();
        document = SKDocument.CreatePdf("tempTestFile.pdf");
        creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);

        pdfInstance = new PDF();
        pdfInstance.documentCreator = creator;
    }

    [TearDown]
    public void TearDown()
    {
        document.Dispose();

        pdfInstance = null;
        File.Delete("tempTestFile.pdf");
    }

    [Test]
    [Author("Can")]
    [Description("De ontwikkelaar geeft aan een placeholders toe te willen voegen.")]
    public void PlaceholderTest()
    {
        File.Delete(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "The_ultimate_test.pdf"));

        /*
        var testImagePath = Placeholders.Image;
        testImagePath = testImagePath.Replace("\\PDForgeAPI.unittests\\bin\\Release\\net7.0\\Utility\\ImagePlaceholders\\PDForge.png",
            "");

        String filePath = testImagePath + "\\PDForgeAPI\\Utility\\ImagePlaceholders\\PDForge.png";
        */

        Assert.DoesNotThrow(() =>
        {
            pdfInstance
                .SetDocumentName("The ultimate test")
                .SetDefaultHeader(Placeholders.Header)
                .SetDefaultFooter(Placeholders.Footer)
                .AddPage(page =>
                {
                    page
                        .AddBody(body =>
                        {
                            body.AddText(Placeholders.LoremIpsum, TextStyles.Title)
                                .AddText(Placeholders.LoremIpsum, TextStyles.Heading)
                                .AddText(Placeholders.LoremIpsum, TextStyles.Subtext)
                                .AddText(Placeholders.LoremIpsum, TextStyles.Text);
                        });
                })
                .AddPage(page =>
                    {
                        page.AddBody(body => { body.AddTable(Placeholders.Table); });
                    })

                .AddPage(page =>
                {
                    page.AddBody(body => { body.AddImage(Placeholders.Image, image => { }); });
                })

                .SaveToFilePath(AppDomain.CurrentDomain.BaseDirectory);
        });
    }
}


