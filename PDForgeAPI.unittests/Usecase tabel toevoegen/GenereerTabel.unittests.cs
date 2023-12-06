using NUnit.Framework;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Pages;
using PDForgeAPI.Document.Pages.Elements.Table;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Usecase_tekst_toevoegen
{
    public class GenereerTabel
    {
        Page page;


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
                        table.Row(rows => { });
                    });
                });

            page.Render();

            //Assert
            var resultTable = result.containers[0];

            Assert.IsTrue(resultTable.elements.Exists(obj => obj.GetType() == typeof(Table)));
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
                            .Row(rows => { });
                        });
                    });
            page.Render();

            //Assert
            var resultTable = result.containers[0];
            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();
            Assert.AreEqual(borderLineWidth, tableInstance.borderLineWidth);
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
                            table.Row(rows => { });
                        });
                    });
            page.Render();

            //Assert
            var resultTable = result.containers[0];
            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();
            Assert.AreEqual(defaultBorderLineWidth, tableInstance.borderLineWidth);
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
                            table.Row(rows => { });
                        });
                    });
            page.Render();

            //Assert
            var resultTable = result.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            Assert.IsTrue(tableInstance.rows.Count > 0);
        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 3b: De ontwikkelaar geeft niet aan hoeveel rijen de tabel moet hebben")]
        public void WhenAddRowsIsNotCalled_ThenThrowException()
        {
            //Assert
            Assert.Throws<ArgumentException>(() =>
            {
                //Act
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                    });
                });
                page.Render();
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
                            table.Row(row =>
                            {
                                row.Column(column => { })
                                .Column(column => { });
                            });
                        });
                    });
            page.Render();

            //Assert
            var resultTable = result.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            Assert.IsTrue(tableInstance.rows[0].columns.Count > 1);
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
                            table.Row(rows =>
                            {

                            });
                        });
                    });
            page.Render();

            //Assert
            var resultTable = result.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            Assert.IsTrue(tableInstance.rows[0].columns.Count > 0);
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
                        table.Row(row =>
                        {
                            row.Column(column =>
                            {
                                column.SetBackgroundColor(backgroundColor);
                            });
                        });
                    });
                });
            page.Render();

            //Assert
            var resultTable = result.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            var resultColor = tableInstance.rows[0].columns[0].backgroundColor;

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
                        table.Row(row =>
                        {
                            row.Column(column =>
                            {
                            });
                        });
                    });
                });
            page.Render();

            //Assert
            var resultTable = result.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            var resultColor = tableInstance.rows[0].columns[0].backgroundColor;

            Assert.AreEqual(SKColor.Empty, resultColor);
        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 6: De ontwikkelaar geeft aan welke maximale breedte de kolom moet zijn")]
        public void WhenSetMaxWidthIsCalled_ThenReturnColumnWithGivenMaxWidth()
        {
            //Arrange
            var maxWidth = 0.01f; //;INCH
            var expectedMaxWidth = maxWidth * 72f; //*72 want INCH

            //Act
            var result = (Page)
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.Row(row =>
                        {
                            row.Column(column =>
                            {
                                column.SetMaxWidth(maxWidth, Unit.INCH);
                            })
                            .Column(column =>
                            {
                                column.SetMaxWidth(maxWidth, Unit.CM);
                            });
                        });
                    });
                });
            page.Render();

            //Assert
            var resultTable = result.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            var resultMaxWidth1 = tableInstance.rows[0].columns[0].maxWidth;

            Assert.AreEqual(expectedMaxWidth, resultMaxWidth1);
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
                        table.Row(row =>
                        {
                            row.Column(column =>
                            {

                            })
                            .Column(column =>
                            {

                            });
                        });
                    });
                });

            result.Render();

            //Assert
            var resultTable = result.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            var resultMaxWidth = tableInstance.rows[0].columns[0].maxWidth;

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
                        table.Row(row =>
                        {
                            row.Column(column =>
                            {
                                column.AddText("test", text =>
                                {
                                    text.SetFont("Arial")
                                    .SetAlignment(Alignment.Center)
                                    .SetTextSize(12);
                                });
                            });
                        });
                    });
                });
            page.Render();

            //Assert
            var resultTable = result.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            var resultColumn = tableInstance.rows[0].columns[0];

            Assert.IsTrue(resultColumn.elements.Count > 0);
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
                        table.Row(row =>
                        {
                            row.Column(column =>
                            {
                            });
                        });
                    });
                });
            page.Render();

            //Assert
            var resultTable = result.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            var resultColumn = tableInstance.rows[0].columns[0];

            Assert.IsTrue(resultColumn.elements.Count == 0);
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
            Assert.Throws<ArgumentException>(() =>
            {
                //Act
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.Row(row =>
                        {
                            row.Column(column =>
                            {
                                column.AddText("test", text =>
                                {
                                    text.SetFont("Arial")
                                    .SetTextSize(20000);
                                });
                            });
                        });
                    });
                });

                page.Render();
            });
        }

        [Test]
        [Author("Pascal")]
        [Description("Extra functies: De ontwikkelaar kan een eigen kleur voor de tabel zelf aangeven")]
        public void WhenSetTableLineColorIsCalled_ThenReturnTableWithGivenLineColor()
        {
            //Arrange
            var tableLineColor = "#FF0000";
            var expectedTableLineColor = new SKColor(255, 0, 0);

            //Act
            page.AddBody(body =>
            {
                body.AddTable(table =>
                {
                    table.SetTableLineColor(tableLineColor)
                    .Row(row =>
                    {
                        row.Column(column =>
                        {

                        });
                    });
                });
            });

            page.Render();

            //Assert
            var resultTable = page.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            var resultColumn = tableInstance.rows[0].columns[0];

            Assert.AreEqual(expectedTableLineColor, resultColumn.tableLineColor);
        }

        [Test]
        [Author("Pascal")]
        [Description("Extra functies: De ontwikkelaar kan zelf een padding toevoegen voor een kolom")]
        public void WhenSetColumnPaddingIsCalled_ThenReturnColumnWithGivenPadding()
        {
            //Arrange
            var columnPadding = 10;

            //Act
            page.AddBody(body =>
            {
                body.AddTable(table =>
                {
                    table.Row(row =>
                    {
                        row.Column(column =>
                        {
                            column.SetColumnPadding(columnPadding)
                            .AddText("test", text =>
                            {
                                text.SetFont("Arial")
                                .SetAlignment(Alignment.Right)
                                .SetTextSize(10);
                            });
                        });
                    });
                });
            });

            page.Render();

            //Assert
            var resultTable = page.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            var resultColumn = tableInstance.rows[0].columns[0];

            Assert.AreEqual(columnPadding, resultColumn.columnPadding);
        }

        [Test]
        [Author("Pascal")]
        [Description("Extra functies: Het systeem kan de hoogte van een tabel berekenen")]
        public void WhenCalculateHeightIsCalledOnTable_ReturnEstimatedHeight()
        {
            //Act
            page.AddBody(body =>
            {
                body.AddTable(table =>
                {
                    table.Row(row =>
                    {
                        row.Column(column =>
                        {
                            column
                            .AddText("test", text =>
                            {
                                text.SetFont("Arial")
                                .SetTextSize(10);
                            });
                        });
                    });
                });
            });

            //Assert
            var height = (page.containers[0].elements.OfType<Table>().FirstOrDefault().CalculateHeight(100));
            Assert.IsNotNull(height);
        }

        [Test]
        [Author("Pascal")]
        [Description("Extra functies: De ontwikkelaar kan een tabel in een tabel tekenen")]
        public void WhenAddTableCalledInsideColumn_ReturnTableWithAddedTable()
        {
            //Act
            page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.Row(row =>
                        {
                            row.Column(column =>
                            {
                                column.AddTable(table =>
                                {
                                    table.Row(row =>
                                    {
                                        row.Column(column =>
                                        {

                                        });
                                    });
                                });
                            });
                        });
                    });
                });
            page.Render();

            //Assert
            var resultTable = page.containers[0];

            var tableInstance = resultTable.elements.OfType<Table>().FirstOrDefault();

            var resultColumn = tableInstance.rows[0].columns[0];

            Assert.IsInstanceOf<Table>(resultColumn.elements[0]);
        }

        [Test]
        [Author("Pascal")]
        [Description("Extra functies: De ontwikkelaar kan meerdere elementen onder een tabel toevoegen op de pagina")]
        public void WhenAddTextIsCalledAfterAddTable_ReturnPageWithHigherYPosition()
        {
            //Act
            var result = (Page)
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.Row(row =>
                        {
                            row.Column(column =>
                            {
                            });
                        });
                    })
                    .AddText("test", text =>
                    {
                        text.SetFont("Arial")
                        .SetAlignment(Alignment.Center)
                        .SetTextSize(10);
                    })
                    .AddText("test", text =>
                    {
                        text.SetFont("Arial")
                        .SetAlignment(Alignment.Right)
                        .SetTextSize(10);
                    });
                });

            page.Render();

            //Assert
            var tableHeight = result.containers[0].elements.OfType<Table>().FirstOrDefault().CalculateHeight(page.canvas.LocalClipBounds.Width - 2 * page.margin);

            Assert.IsTrue(result.currentVerticalPosition > tableHeight);
        }

        [Test]
        public void integration()
        {
            PDForge.Create()
            .SetDocumentName("Tabel integratie test")
            .AddPage(page =>
            {
                page.AddBody(body =>
                {
                    body.AddTable(table =>
                    {
                        table.SetBorderLineWidth(10)
                        .Row(row =>
                        {
                            row.Column(column =>
                            {
                                column
                                .SetBackgroundColor(Colors.LightBlue.Medium);
                            })
                            .Column(column =>
                            {

                            });
                        })
                        .Row(row =>
                        {
                            row.Column(column => { })
                            .Column(column =>
                            {
                                column
                                .AddText("TestTest", text =>
                                {
                                    text
                                    .SetTextSize(20)
                                    .SetTextColor(Colors.Black);
                                });
                            })
                            .Column(column =>
                            {

                            });
                        });
                    });
                });
            })
            .GeneratePDF();
        }

        [Test]
        public void integrationtest()
        {
            PDForge.Create()
                .SetDocumentName("tableTest")
                .AddPage(page =>
                {
                    page.AddBody(body =>
                    {
                        body.AddText("MyAwesomeTable", text =>
                        {
                            text.SetFont(Fonts.TimesNewRoman)
                            .SetAlignment(Utility.Alignment.Center)
                            .SetBold()
                            .SetTextSize(32);
                        })
                        .AddTable(table =>
                        {
                            table.Row(row =>
                            {
                                row.Column(column =>
                                {
                                    column.AddText("test1", text =>
                                    {
                                        text.SetFont("Arial")
                                        .SetTextSize(12);
                                    });
                                })
                                .Column(column =>
                                {
                                    column.SetBackgroundColor("#88d5b9")
                                    .AddText("test2", text =>
                                    {
                                        text.SetFont("Arial")
                                        .SetTextSize(12);
                                    });
                                });
                            })
                            .Row(row =>
                            {
                                row.Column(column =>
                                {
                                    column.SetColumnPadding(10)
                                    .AddText("test2.1", text =>
                                    {
                                        text.SetFont("Arial")
                                        .SetTextSize(12);
                                    });
                                })
                                .Column(column =>
                                {
                                    column.SetColumnPadding(10)
                                    .SetMaxWidth(1, Unit.INCH)
                                    .AddText("test2.2", text =>
                                    {
                                        text.SetFont("Arial")
                                        .SetAlignment(Utility.Alignment.Center)
                                        .SetTextSize(12);
                                    });
                                })
                                .Column(column =>
                                {
                                    column.SetColumnPadding(10)
                                    .AddText("test2.3", text =>
                                    {
                                        text.SetFont("Arial")
                                        .SetAlignment(Utility.Alignment.Right)
                                        .SetTextSize(12);
                                    });
                                });
                            })
                            .Row(row =>
                            {
                                row.Column(column =>
                                {
                                    column.AddText("TABLECEPTION", text =>
                                    {
                                        text.SetFont("Arial")
                                        .SetBold()
                                        .SetTextColor("#00FF00")
                                        .SetAlignment(Utility.Alignment.Center)
                                        .SetTextSize(25);
                                    })


                                    .AddTable(table =>
                                    {
                                        table.SetBorderLineWidth(5)
                                        .Row(row =>
                                        {
                                            row.Column(column =>
                                            {
                                                column.AddText("table", text =>
                                                {
                                                    text.SetFont("Arial")
                                                    .SetStrikethrough()
                                                    .SetTextColor("#FF0000")
                                                    .SetTextSize(12);
                                                });
                                            })
                                            .Column(column =>
                                            {
                                                column.AddText("table2", text =>
                                                {
                                                    text.SetFont("Arial")
                                                    .SetUnderline()
                                                    .SetTextSize(12);
                                                });
                                            });
                                        });
                                    });
                                });
                            })
                            .Row(row =>
                            {
                                row.Column(column =>
                                {
                                    column.AddText(Placeholders.LoremIpsum, text =>
                                    {
                                        text.SetFont("Arial")
                                .SetItalics()
                                .SetAlignment(Utility.Alignment.Center)
                                .SetTextSize(12);
                                    });
                                });
                            });
                        });
                    });
                })
                .GeneratePDF();
        }

    }
}
