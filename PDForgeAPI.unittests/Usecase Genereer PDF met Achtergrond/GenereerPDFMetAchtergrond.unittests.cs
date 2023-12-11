using FluentAssertions;
using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Exceptions.Image;
using PDForgeAPI.Utility;
using SkiaSharp;
using System.Reflection;

namespace PDForgeAPI.unittests.Usecase_Genereer_PDF_met_Achtergrond
{
    public class GenereerPDFMetAchtergrond
    {
        PDF document;
        string filePath;
        string wrongFileFilePath;

        [SetUp]
        public void setup()
        {
            document = new PDF();
           
            var directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location).Replace(@"file:/", string.Empty);
            var directoryOffimageFolder = directory.Replace(@"/bin/Debug/net7.0", string.Empty);
            filePath = Path.Combine(directoryOffimageFolder, "Usecase Genereer PDF met Achtergrond/images/Bill.jpeg");
            wrongFileFilePath = Path.Combine(directoryOffimageFolder, "Usecase Genereer PDF met Achtergrond/images/test.docx");
           
           /*
            // Relatief pad vanuit de map waarin de uitvoerbare assembly zich bevindt
            var relativeImagePath = Path.Combine("Usecase Genereer PDF met Achtergrond", "images", "Bill.jpeg");

            // Het absolute pad naar de map waarin de uitvoerbare assembly zich bevindt
            var directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            // Het absolute pad naar de afbeelding op basis van het relatieve pad
            filePath = Path.Combine(directory, relativeImagePath);

            // Controleer of het absolute pad correct is
            Console.WriteLine($"Absolute Image Path: {filePath}");
           */
        }
        //C:\Users\jan22\OneDrive\Bureaublad\Han\2e jaar\2e periode\OOSE-project\covadis---pdforge\PDForgeAPI.unittests\Usecase Genereer PDF met Achtergrond\images\Bill.jpeg

        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 1: De ontwikkelaar besluit om de achtergrond kleur aan te passen.")]
        public void WhenSetBackgroundColorCalled_ThenCreateBackground()
        {
           

            //Act
            document.SetBackgroundColor(Colors.Blue.Accent1);

            //Assert
            Assert.NotNull(document.backgroundBuilder);
            document.backgroundBuilder.Should().NotBeNull();

        }

        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 2: De ontwikkelaar kiest een kleur die geldig is.")]
        public void WhenSetBackgroundColor_ThenChangeVariableColor()
        {
            // arrange
            string color = Colors.Blue.Accent1;
            SKColor expectedResult = Colors.ToSKColor(color);
            //Act
            document.SetBackgroundColor(color);
            //Assert
            document.backgroundBuilder.color.Equals(expectedResult);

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
            var result = document.SetBackgroundImage(filePath);

            //Assert
            Assert.IsNotNull(document.backgroundBuilder);

        }


        [Test]
        [Author("Jannis")]
        [Description("Usecase stap 5: De ontwikkelaar kiest een afbeelding die geldig is.")]
        public void WhenSetBackgroundImageCalled_ThenChangeVariableImage()
        {
            // arrange

            document.SetBackgroundImage(filePath);

            //Act

            //Assert
            Assert.IsNotNull(document.backgroundBuilder.image);


        }

        [Test]
        [Author("Jannis")]
        [Description("Alternatief scenario usecase stap 6: De ontwikkelaar geeft een foute path mee.")]
        public void WhenSetBackgroundImageWrongPath_ThenThrowException()
        {
            //Assert
            Assert.Throws<FileNotFoundException>(() => document.SetBackgroundImage("wrongPath"));
            //Act


        }
        [Test]
        [Author("Jannis")]
        [Description("Alternatief scenario unittest 7: De ontwikkelaar verwijst met de path naar een bastand dat geen image is.")]
        public void WhenSetBackgroundImageWrongFile_ThenThrowException()
        {

            Stream emptyStream = new MemoryStream();
            emptyStream.Write(new byte[0]);

            //Assert
            Assert.Throws<ReadStreamErrorException>(() => document.SetBackgroundImage(emptyStream));
            //Act


        }

        /*
        [Test]
        public void InterGrationTestBackgroundColor() {
            PDForge.Create()
                .SetDocumentName("InterGrationTestBackgroundColor")
                .SetBackgroundColor(Colors.Red.Medium)
                .AddPage(page =>
                {
                    page.AddBody(body =>
                    {
                        body.AddText("test", Text =>
                            { });
                    });

                })
            .GeneratePDF();
        }

        
        [Test]
        public void InterGrationTestBackgroundColorWrongHexCodeColor()
        {
            PDForge.Create()
                .SetDocumentName("InterGrationTestBackgroundWrongHexCodeColor")
                .SetBackgroundColor("wrongHexCode")
                .AddPage(page =>
                {
                    page.AddBody(body =>
                    {
                        body.AddText("test", Text =>
                        { });
                    });

                })
            .GeneratePDF();
        }
        
        [Test]
        public void InterGrationTestBackgroundImage()
        {

            PDForge.Create()
                .SetDocumentName("InterGrationTestBackgroundImage")
                .SetBackgroundImage(filePath)
                .AddPage(page =>
                {
                    page.AddBody(body =>
                    {
                        body.AddText("test", Text =>
                        { });
                    });

                })
            .GeneratePDF();
        }
        
        [Test]
        public void InterGrationTestBackgroundImageWrongPath()
        {
            PDForge.Create()
                .SetDocumentName("InterGrationTestwrongPath")
                .SetBackgroundImage("wrongPath")
                .AddPage(page =>
                {
                    page.AddBody(body =>
                    {
                        body.AddText("test", Text =>
                        { });
                    });

                })
            .GeneratePDF();
        }
        
        [Test]
        public void InterGrationTestBackgroundImageWrongFile()
        {
            PDForge.Create()
                .SetDocumentName("wrongFileFilePath")
                .SetBackgroundImage(wrongFileFilePath)
                .AddPage(page =>
                {
                    page.AddBody(body =>
                    {
                        body.AddText("test", Text =>
                        { });
                    });

                })
            .GeneratePDF();
        }
        */

    }
}