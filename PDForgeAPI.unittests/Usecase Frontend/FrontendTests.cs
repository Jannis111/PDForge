using NUnit.Framework;
using PDForgeAPI.Utility;

namespace PDForgeAPI.Usecase_Frontend;
[TestFixture]
public class FrontendTests
{
    [Test]
    public void tempTesting()
    {
        var Pdf = PDForge.Create().AddPage(builder =>
        {
            builder.AddBody(configureBody =>
            {
                configureBody.AddText("tekst", textBuilder =>
                {
                    textBuilder.SetBold().SetAlignment(Alignment.Left);
                });
            });

        });
            // static
            PDForge.Preview(Pdf); 
    }

    
}