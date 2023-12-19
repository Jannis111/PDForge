using NUnit.Framework;

namespace PDForgeAPI.Usecase_Frontend;
[TestFixture]
public class FrontendTests
{
    [Test]
    public void tempTesting()
    {
        PDForge.Create().AddPage(builder =>
        {
            // builder.AddBody(configureBody =>
            // {
            //     configureBody.AddText("tekst", textBuilder =>
            //     {
            //         textBuilder.SetBold();
            //     });
            // });
                
        }).Preview();
    }
}