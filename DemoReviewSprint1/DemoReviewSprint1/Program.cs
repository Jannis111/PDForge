using PDForgeAPI;
using PDForgeAPI.Document;
using PDForgeAPI.Utility;

public class Program

{
    static void Main(string[] args)
    {
        PDForge.Create()
            //Filepath 
            //.SetFilePath("Wrong path")
            //.SetFilePath("C:\\Users\\zeyne\\Documents")

            //Document naam
            .SetDocumentName("DemoReviewSprint1")

            //Dimensies en marges
            .SetDimensions(20,40,Unit.INCH)
            .SetMargins(1,Unit.INCH)
            //te grote marges zorgen voor een error
            //.SetDimensions(10, 20, Unit.INCH)
            //.SetMargins(8, Unit.INCH)

            //Pagina
            /**/
            .AddPage(page =>
            {
                page.AddText(Placeholders.LoremIpsum, text =>
                {
                    //Tekstgrootte
                    text.SetTextSize(20)
                    //text.SetTextSize(1000)
                    .SetFont(Fonts.TimesNewRoman)
                    .SetAlignment(Alignment.Center)
                    .SetTextColor(Colors.Red.Lighten4)
                    .SetBold();

                })
                .AddText(Placeholders.LoremIpsum, text =>
                {
                    text.SetTextSize(20)
                    .SetFont(Fonts.TimesNewRoman)
                    .SetAlignment(Alignment.Center)
                    .SetTextColor(Colors.Red.Medium)
                    .SetItalics();

                });
            })
                       
            .GeneratePDF();
    }
}





