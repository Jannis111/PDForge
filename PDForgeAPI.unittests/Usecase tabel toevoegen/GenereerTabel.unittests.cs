using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Interfaces;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Components;
using SkiaSharp;

namespace PDForgeAPI.Usecase_tekst_toevoegen
{
    public class GenereerTabel
    {
#pragma warning disable CS8618 // SetUp-methode wordt altijd aangeroepen voordat de testmethodes worden aangeroepen
        Page page;
#pragma warning restore CS8618

        [SetUp]
        public void Setup()
        {
            var canvas = new SKCanvas(new SKBitmap(800, 800));
            page = new Page(canvas, 72);
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 1: De ontwikkelaar geeft aan een tabel te willen genereren")]
        public void WhenAddTableIsCalled_ThenAddTableToElementContainer()
        {
            //Arrange

            //Act
            var result = (Page)
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.AddRows(rows =>
                        {
                            rows.Row(rows => { });
                        });
                    });
                });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            Assert.IsTrue((resultTable.elements.Any(obj => obj.GetType() == typeof(ITableBuilder))));
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 2: De ontwikkelaar geeft aan hoe dik de lijnen van de tabel moeten zijn")]
        public void WhenSetBorderLineWidthIsCalled_ThenSaveBorderLineWidthInTable()
        {
            //Arrange
            var borderLineWidth = 2;

            //Act
            var result = (Page)
                    page.AddBody(body =>
                    {
                        body.AddTable(table =>
                        {
                            table.SetBorderLineWidth(borderLineWidth)
                            .AddRows(rows =>
                            {
                                rows.Row(rows => { });
                            });
                        });
                    });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            var resultLineWidth = resultTable.elements.Any(obj => obj.GetType() == typeof(ITableBuilder)).BorderLineWidth;
            Assert.AreEqual(borderLineWidth, resultLineWidth);
        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 2a: De ontwikkelaar geeft niet aan hoe dik de lijnen van de tabel moeten zijn")]
        public void WhenSetBorderLineWidthIsNotCalled_ThenSaveDefaultBorderLineWidthInTable()
        {
            //Arrange
            var defaultBorderLineWidth = 1;

            //Act
            var result = (Page)
                    page.AddBody(body =>
                    {
                        body.AddTable(table =>
                        {
                            table.AddRows(rows =>
                            {
                                rows.Row(rows => { });
                            });
                        });
                    });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            var resultLineWidth = resultTable.elements.Any(obj => obj.GetType() == typeof(ITableBuilder)).BorderLineWidth;
            Assert.AreEqual(defaultBorderLineWidth, resultLineWidth);
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 3: De ontwikkelaar geeft aan hoeveel rijen de tabel moet hebben")]
        public void WhenAddRowsIsCalled_ThenAddGivenRowsToTable()
        {
            //Act
            var result = (Page)
                    page.AddBody(body =>
                    {
                        body.AddTable(table =>
                        {
                            table.AddRows(rows =>
                            {
                                rows.Row(rows => { });
                            });
                        });
                    });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            Assert.IsTrue(resultTable.elements.Where(table => table.GetType() == typeof(ITableBuilder)).rows.Count > 0);
        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 3b: De ontwikkelaar geeft niet aan hoeveel rijen de tabel moet hebben")]
        public void WhenAddRowsIsNotCalled_ThenThrowException()
        {
            //Assert
            Assert.Throws<Exception>(() =>
            {
                //Act
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.AddRows(rows =>
                        {

                        });
                    });
                });
            });
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 4: De ontwikkelaar geeft aan welke kolommen een rij moet bevatten")]
        public void WhenAddColumnsIsCalled_ThenAddGivenColumnsToRow()
        {
            //Act
            var result = (Page)
                    page.AddBody(body =>
                    {
                        body.AddTable(table =>
                        {
                            table.AddRows(rows =>
                            {
                                rows.Row(row =>
                                {
                                    row.AddColumns(columns =>
                                    {
                                        columns.Column(column => { });
                                    });
                                })
                                .Row(row =>
                                    {
                                        row.AddColumns(columns =>
                                        {
                                            columns.Column(column => { });
                                        });
                                    });
                            });
                        });
                    });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            Assert.IsTrue(resultTable.elements.Where(table => table.GetType() == typeof(ITableBuilder)).rows.columns.Count > 1);
        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 4c: De ontwikkelaar geeft geen kolom aan die toegevoegd moet worden aan een rij")]
        public void WhenAddColumnsIsNotCalled_ThenAddEmptyColumnToRow()
        {
            //Act
            var result = (Page)
                page.AddBody(body =>
                    {
                        body.AddTable(table =>
                        {
                            table.AddRows(rows =>
                            {
                                rows.Row(rows =>
                                {

                                });
                            });
                        });
                    });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            Assert.IsTrue(resultTable.elements.Where(table => table.GetType() == typeof(ITableBuilder)).rows.columns.Count > 0);
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 5: De ontwikkelaar geeft aan welke achtergrondkleur een kolom moet bevatten")]
        public void WhenSetBackgroundColorIsCalled_ThenReturnColumnWithGivenBackgroundColor()
        {
            //Arrange
            var backgroundColor = "#FF0000";
            var expectedBackgroundColor = new SKColor(255, 0, 0);

            //Act
            var result = (Page)
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.AddRows(rows =>
                        {
                            rows.Row(row =>
                            {
                                row.AddColumns(columns =>
                                {
                                    columns.Column(column =>
                                    {
                                        column.SetBackgroundColor(backgroundColor);
                                    });
                                });
                            });
                        });
                    });
                });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            var resultColor = resultTable.elements.Where(table => table.GetType() == typeof(ITableBuilder)).rows.columns[0].BackgroundColor;
            Assert.AreEqual(expectedBackgroundColor, resultColor);
        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 5d: De ontwikkelaar geeft niet aan welke achtergrondkleur het vakje moet hebben")]
        public void WhenSetBackgroundColorIsNotCalled_ThenReturnColumnWithEmptyBackgroundColor()
        {
            //Act
            var result = (Page)
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.AddRows(rows =>
                        {
                            rows.Row(row =>
                            {
                                row.AddColumns(columns =>
                                {
                                    columns.Column(column =>
                                    {
                                        column.SetBackgroundColor(backgroundColor);
                                    });
                                });
                            });
                        });
                    });
                });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            var resultColor = resultTable.elements.Where(table => table.GetType() == typeof(ITableBuilder)).rows.columns[0].BackgroundColor;
            Assert.IsNull(resultColor);
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 6: De ontwikkelaar geeft aan welke maximale breedte de kolom moet zijn")]
        public void WhenSetMaxWidthIsCalled_ThenReturnColumnWithGivenMaxWidth()
        {
            //Arrange
            var maxWidth = 1.5; //;INCH
            var expectedMaxWidth = 1.5 * 72; //*72 want INCH

            //Act
            var result = (Page)
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.AddRows(rows =>
                        {
                            rows.Row(row =>
                            {
                                row.AddColumns(columns =>
                                {
                                    columns.Column(column =>
                                    {
                                        column.SetMaxWidth(maxWidth, Unit.INCH);
                                    });
                                });
                            });
                        });
                    });
                });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            var resultMaxWidth = resultTable.elements.Where(table => table.GetType() == typeof(ITableBuilder)).rows.columns[0].maxWidth;
            Assert.AreEqual(expectedMaxWidth, resultMaxWidth);
        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 6e: De ontwikkelaar geeft geen maximale breedte voor de kolom")]
        public void WhenSetMaxWidthIsNotCalled_ThenReturnColumnWithCalculatedWidthBasedOnPageDimensions()
        {
            //Arrange
            var canvas = new SKCanvas(new SKBitmap(1000, 2000));
            var margin = 100;
            page = new Page(canvas, margin);

            var maxTableWidth = page.canvas.LocalClipBounds.Width - (margin * 2);
            var columnCount = 2;
            var maxColumnWidth = maxTableWidth / columnCount;

            //Act
            var result = (Page)
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.AddRows(rows =>
                        {
                            rows.Row(row =>
                            {
                                row.AddColumns(columns =>
                                {
                                    columns.Column(column =>
                                    {

                                    })
                                    .Column(column =>
                                    {

                                    });
                                });
                            });
                        });
                    });
                });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            var resultMaxWidth = resultTable.elements.Where(table => table.GetType() == typeof(ITableBuilder)).rows.columns[0].maxWidth;
            Assert.AreEqual(maxColumnWidth, resultMaxWidth);
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 7: De ontwikkelaar geeft aan welk element een kolom moet bevatten ")]
        public void WhenAddElementIsCalled_ThenReturnColumnWithSavedElement()
        {
            //Act
            var result = (Page)
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.AddRows(rows =>
                        {
                            rows.Row(row =>
                            {
                                row.AddColumns(columns =>
                                {
                                    columns.Column(column =>
                                    {
                                        column.AddText("test", text =>
                                        {
                                            text.SetFont("Arial")
                                            .SetTextSize(12);
                                        });
                                    });
                                });
                            });
                        });
                    });
                });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            Assert.IsTrue(resultTable.elements.Where(table => table.GetType() == typeof(ITableBuilder)).rows.columns[0].elements.Count > 0);

        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 7f: De ontwikkelaar geeft niet aan welk element een kolom moet bevatten")]
        public void WhenAddElementIsNotCalled_ThenReturnColumnWithoutElements()
        {
            //Act
            var result = (Page)
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.AddRows(rows =>
                        {
                            rows.Row(row =>
                            {
                                row.AddColumns(columns =>
                                {
                                    columns.Column(column =>
                                    {

                                    });
                                });
                            });
                        });
                    });
                });

            //Assert
            var resultTable = (ElementContainer)result.containers.Where(container => container.GetType() == typeof(Body));
            Assert.IsTrue(resultTable.elements.Where(table => table.GetType() == typeof(ITableBuilder)).rows.columns[0].elements.Count == 0);
        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 7g:  De ontwikkelaar geeft een element die te groot voor de maximale breedte van de kolom of paginamarge is")]
        public void WhenAddElementIsCalledWithTooLargeElement_ThenThrowException()
        {
            //Arrange
            var canvas = new SKCanvas(new SKBitmap(300, 300));
            page = new Page(canvas, 72);

            //Assert
            Assert.Throws<Exception>(() =>
            {
                //Act
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.AddRows(rows =>
                        {
                            rows.Row(row =>
                            {
                                row.AddColumns(columns =>
                                {
                                    columns.Column(column =>
                                    {
                                        column.AddText("test", text =>
                                        {
                                            text.SetFont("Arial")
                                            .SetTextSize(200);
                                        });
                                    });
                                });
                            });
                        });
                    });
                });
            });
        }
    }
}
