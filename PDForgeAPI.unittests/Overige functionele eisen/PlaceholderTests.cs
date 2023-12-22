
using NSubstitute;
using NSubstitute;
using NUnit.Framework;
using PDForgeAPI.Document.Document;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Document.Pages.Components.Interfaces;
using PDForgeAPI.Document.Pages.Elements;
using PDForgeAPI.Document.Pages.Elements.PageNumber;
using PDForgeAPI.Document.Pages.Elements.PageNumber.NumberStyle;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.unittests.Overige_functionele_eisen;

public class PlaceholderTests
{
    PDF pdfInstance;
    Page page;
    SKDocument document;
    Text text;
    ElementContainer container;
    
    Action<IFooterBuilder> defaultFooterAction;
    Footer footerInstance;
    
    Action<IHeaderBuilder> defaultHeaderAction;
    Header headerInstance;

    [SetUp]
    public void SetUp()
    {
        var creator = Substitute.For<IDocumentCreator>();
        document = SKDocument.CreatePdf("tempTestFile.pdf");
        creator.CreateDocument(Arg.Any<Stream>(), Arg.Any<SKDocumentPdfMetadata>()).Returns(document);
        
        container = new ElementContainer();
        
        pdfInstance = new PDF();
        pdfInstance.documentCreator = creator;

        defaultFooterAction = footer => footer.SetMargins(1, Unit.INCH);
        footerInstance = new Footer(1);
        
        defaultHeaderAction = header => header.SetMargins(1, Unit.INCH);
        headerInstance = new Header();
        
        var canvas = new SKCanvas(new SKBitmap(800, 800));
        page = new Page(canvas, 72);

    }

    [TearDown]
    public void TearDown()
    {
        document.Dispose();

        page.canvas.Discard();
        page.canvas.Dispose();

        pdfInstance = null;
        File.Delete("tempTestFile.pdf");
    }
    
    [Test]
    [Author("Can")]
    [Description("De ontwikkelaar geeft aan een placeholders toe te willen voegen.")]
    public void PlaceholderTest()
    {
        File.Delete(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "The_ultimate_test.pdf"));

        var testImagePath = Placeholders.Image;
        testImagePath = testImagePath.Replace("\\PDForgeAPI.unittests\\bin\\Release\\net7.0\\Utility\\ImagePlaceholders\\PDForge.png",
            "");
        
        String filePath = testImagePath +  "\\PDForgeAPI\\Utility\\ImagePlaceholders\\PDForge.png";
        
        PDForge.Create()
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
                page.AddBody(body => { body.AddImage(filePath, image => { }); });
            })
            
            .SaveToFilePath(AppDomain.CurrentDomain.BaseDirectory);

         }
    }


