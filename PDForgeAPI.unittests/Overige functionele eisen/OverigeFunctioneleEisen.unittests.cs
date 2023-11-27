using NUnit.Framework;
using PDForgeAPI.Document;

namespace PDForgeAPI.unittests.Overige_functionele_eisen
{
    public class OverigeFunctioneleEisen
    {

        [Test]
        [Author("Pascal")]
        [Description("Overige functionele eis: Een ontwikkelaar kan aangeven waar de gegenereerde PDF wordt opgeslagen")]
        public void WhenSetFilePathIsCalled_ThenReturnPDFWithGivenPath()
        {
            //Arrange
            var customPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var customName = "CustomPathTest";

            //Act
            var document = (PDF)PDForge
                .Create()
                .SaveToFilePath(customPath)
                .SetDocumentName(customName);


            //Assert
            Assert.AreEqual(Path.Combine(customPath, customName + ".pdf"), Path.Combine(document.path, document.name + ".pdf"));
        }

        [Test]
        [Author("Pascal")]
        [Description("Overige functionele eis alternatief scenario: Een ontwikkelaar kan aangeven waar de gegenereerde PDF wordt opgeslagen")]
        public void WhenSetFilePathIsCalledWithExistingFile_ThenReturnIOException()
        {
            //Arrange
            var customPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var customName = "ExistingFile";

            //Clean up
            File.Delete(Path.Combine(customPath, customName + ".pdf"));

            //Act
            PDForge
                .Create()
                .SaveToFilePath(customPath)
                .SetDocumentName(customName)
                .AddPage(page => { })
                .GeneratePDF();


            //Assert
            Assert.Throws<IOException>(() =>
                PDForge
                .Create()
                .SaveToFilePath(customPath)
                .SetDocumentName(customName)
            );
        }
    }
}
