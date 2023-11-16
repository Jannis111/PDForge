using NUnit.Framework;
using PDForge.Document;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDForge.unittests.Usecase_Genereer_PDF
{
    public class JannisTests
    {
        [Test]
        [Author("Jannis Geerts")]
        [Description("Usecase stap 4: De ontwikkelaar geeft de marges van de pagina aan")]
        public void WhenSetMarginsIsCalled_ThenReturnSKDocumentWithGivenMargins()
        {
            //arrange
            PDF document = new PDF();

            //act
            var expectedResult = document.SetMargins(10, Unit.CM);
            var result = (PDF)PDForge.Create().SetMargins(10, Unit.CM);

            //assert
            Assert.AreEqual(expectedResult, result);
            //verander naar: (result.document).Should().BeEquivalentTo(expectedResult);
        }

        [Test]
        [Author("Jannis Geerts")]
        [Description("Usecase stap 4: De ontwikkelaar geeft geen marges aan bij de pagina")]
        public void WhenSetMarginsIsNotCalled_ThenReturnSKDocumentWithDefaultMargins()
        {
            //arrange
            SKRect expectedSKRect = new SKRect(72, 72, (float)523.44, (float)523.44);

            //act
            PDF result = (PDF)PDForge.Create();

            //assert
            Assert.AreEqual(expectedSKRect, result.margin);
            //verander naar: (result.margin).Should().BeEquivalentTo(expectedSKRect);
        }

    }
}
