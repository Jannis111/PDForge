using NUnit.Framework;
using PDForge;
using SkiaSharp;

namespace PDForge.unittests.Usecase_Genereer_PDF
{
    public class GenereerPDF
    {

        [Test]
        [Author("Can, Jannis en Pascal")]
        public void WhenCreateIsCalled_ThenReturnNewSKDocument()
        {
            var defaultname = "untitled";
            var defaultPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, defaultname + ".pdf");

            var expectedResult = SKDocument.CreatePdf(defaultPath);

            var result = PDForge.Create();

            Assert.AreEqual(expectedResult, result);
        }
    }
}
