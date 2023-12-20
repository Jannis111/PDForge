using NUnit.Framework;
using PDForgeAPI.Utility;

namespace PDForgeAPI.Usecase_Frontend;
[TestFixture]
public class FrontendTests
{
    [Test]
    [Author("Pascal")]
    [Description("Test if previewer can be called")]
    public void WhenPreviewIsCalled_ThenDontThrow()
    {
        //Arrange
        var result = PDForge.Create()
            .AddPage(page =>
            {
                page.AddFooter(footer =>
                {
                    footer.AddText(Placeholders.LoremIpsum, text =>
                    {
                        text.SetTextSize(20);
                    });
                })
                .AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.Row(row =>
                        {
                            row.Column(cell =>
                            {
                                cell.AddText("test", TextReader => { });
                            })
                            .Column(cell =>
                            {
                                cell.SetMaxWidth(0.5f, Document.Unit.INCH)
                                .AddText("test", TextReader => { });
                            });
                        });
                    });
                });
            });
        
        //Assert
        Assert.DoesNotThrow(() => result.Preview());
    }



}