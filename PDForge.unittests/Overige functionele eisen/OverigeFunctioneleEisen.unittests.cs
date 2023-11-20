using NUnit.Framework;
using PDForge.Document;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDForge.unittests.Overige_functionele_eisen
{
    public class OverigeFunctioneleEisen
    {

        [Test]
        [Author("Pascal")]
        [Description("Overige functionele eis: Een ontwikkelaar kan aangeven waar de gegenereerde PDF wordt opgeslagen")]
        public void WhenSetFilePathIsCalled_ThenReturnSKDocumentWithGivenPath()
        {
            //Arrange
            var customPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var customName = "CustomPathTest";

            //Act
            var document = (PDF)PDForge
                .Create()
                .SetFilePath(customPath)
                .SetDocumentName(customName);


            //Assert
            Assert.IsTrue(File.Exists(Path.Combine(customPath, customName + ".pdf")));

            //Clean up
            document.document.Close();
            document.document.Dispose();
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

            //Act
            var document = (PDF)PDForge
                .Create()
                .SetFilePath(customPath)
                .SetDocumentName(customName);


            //Assert
            Assert.Throws<IOException>(() =>
                PDForge
                .Create()
                .SetFilePath(customPath)
                .SetDocumentName(customName)
            );

            //Clean up
            document.document.Close();
            document.document.Dispose();
            File.Delete(Path.Combine(customPath, customName + ".pdf"));
        }
    }
}
