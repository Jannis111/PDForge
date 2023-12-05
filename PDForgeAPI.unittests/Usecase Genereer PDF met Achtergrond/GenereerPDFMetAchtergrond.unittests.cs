using FluentAssertions;
using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.unittests.Usecase_Genereer_PDF_met_Achtergrond
{
    public class GenereerPDFMetAchtergrond
    {
        PDF document;
        [SetUp]
        public void setup() {
            document = new PDF();
        }

        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 1: De ontwikkelaar besluit om de achtergrond kleur aan te passen.")]
        public void WhenSetBackgroundColorCalled_ThenCreateBackground() {


            //Act
            var result = document.SetBackgroundColor(Colors.Blue.Accent1);

            //Assert
            document.background.Should().NotBeNull();
           
        }

        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 2: De ontwikkelaar kiest een kleur die geldig is.")]
        public void WhenSetBackgroundColor_ThenChangeVariableColor()
        {
            // arrange
            string color = Colors.Blue.Accent1;

           document.SetBackgroundColor(color);

            SKColor expectedResult = Colors.ToSKColor(color);
            
            //Act

            //Assert
            document.background.color.Equals(expectedResult);

        }

        [Test]
        [Author("Jannis")]
        [Description("Alternatief scenario usecase stap 3: De ontwikkelaar kiest een ongeldige kleur.")]
        public void WhenToSKColorCalledWrongHexCodeColor_ThenThrowException()
        {
            //Assert
            Assert.Throws<ArgumentException>(() => document.SetBackgroundColor("test"));

        }


        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 4: De ontwikkelaar kiest een afbeelding als achtergrond.")]
        public void WhenSetBackgroundImageCalled_ThenCreateBackground()
        {
            //Act
            var result = document.SetBackgroundImage("test");

            //Assert
            document.background.Should().NotBeNull();

        }

        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 5: De ontwikkelaar kiest een afbeelding die geldig is.")]
        public void WhenSetBackgroundImageCalled_ThenChangeVariableImage() {
            // arrange
           
            document.SetBackgroundImage("../images/Bill.jpeg");

            //Act

            //Assert
            Assert.IsNotNull(document.background.image);
          

        }

        [Test]
        [Author("Jannis")]
        [Description("Alternatief scenario usecase stap 6: De ontwikkelaar geeft een foute path mee.")]
        public void WhenSetBackgroundImageWrongPath_ThenThrowException() {
            //Assert
            Assert.Throws<ArgumentException>(() => document.SetBackgroundImage("wrongPath"));
            //Act


        }
        [Test]
        [Author("Jannis")]
        [Description("Alternatief scenario unittest 7: De ontwikkelaar verwijst met de path naar een bastand dat geen image is.")]
        public void WhenSetBackgroundImageWrongFile_ThenThrowException()
        {
            //Assert
            Assert.Throws<ArgumentException>(() => document.SetBackgroundImage("../images/test.docx"));
            //Act


        }
        

    } 
}