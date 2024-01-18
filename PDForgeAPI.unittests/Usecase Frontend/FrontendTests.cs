using NUnit.Framework;
using PDForgeAPI.Utility;

namespace PDForgeAPI.Usecase_Frontend;
[TestFixture]
public class FrontendTests
{
    [Test]
    [Author("Pascal")]
    [Description("Test if previewer can be called")]
    public async Task WhenPreviewIsCalled_ThenDontThrowAsync()
    {
        //Arrange
        var result = PDForge.Create()
            .AddPage(page =>
            {
                page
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
                                cell.SetMaxWidth(0.5f, Unit.INCH)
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