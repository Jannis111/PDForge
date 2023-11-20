using PDForge.Document;

public class Program
{
    static void Main(string[] args)
    {
        PDForge.PDForge.Create()
            .SetDocumentName("Test")
            .SetDimensions(20, 40, Unit.INCH)
            .SetMargins(20, Unit.INCH)
            .AddPage(action =>
            {

            })
            .GeneratePDF();
    }

}
