/*
using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Pages;

namespace PDForgeAPI.unittests.Overige_functionele_eisen
{
    public class OverigeFunctioneleEisen
    {
        
        [Test]
        [Author("Pascal")]
        [Description("Overige functionele eis: Een ontwikkelaar kan aangeven waar de gegenereerde PDF wordt opgeslagen")]
        public void WhenSaveToFilePathIsCalled_ThenSavePDFToFilePath()
        {
            //Arrange
            var customPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var customName = "CustomPathTest";

            //Act
            PDForge
                .Create()
                .SetDocumentName(customName)
                .AddPage(page => { })
                .SaveToFilePath(customPath);

            //Assert
            File.Exists(customPath + customName + ".pdf");

            //Clean up
            File.Delete(Path.Combine(customPath, customName + ".pdf"));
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
                .SetDocumentName(customName)
                .AddPage(page => { })
                .SaveToFilePath(customPath);


            //Assert
            Assert.Throws<IOException>(() =>
                PDForge
                .Create()
                .SetDocumentName(customName)
                .AddPage(page => { })
                .SaveToFilePath(customPath)
            );
        }

        [Test]
        [Author("Pascal")]
        [Description("Overige functionele eis: Een ontwikkelaar kan aangeven waar de gegenereerde PDF wordt opgeslagen")]
        public void WhenSaveAsStreamIsCalled_ThenSavePDFToStream()
        {
            //Arrange
            var customName = "CustomPathTest";

            //Act
            var result = PDForge
                .Create()
                .SetDocumentName(customName)
                .AddPage(page => { })
                .SaveAsStream();

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0));
        }
    }
}
*/