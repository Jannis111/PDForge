using NUnit.Framework;

namespace PDForgeAPI.Usecase_tekst_toevoegen
{
    public class GenereerTabel
    {

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 1: De ontwikkelaar geeft aan een tabel te willen genereren")]
        public void WhenAddTableIsCalled_ThenAddTableToElementContainer()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 2: De ontwikkelaar geeft aan hoe dik de lijnen van de tabel moeten zijn")]
        public void WhenSetBorderLineWidthIsCalled_ThenSaveBorderLineWidthInTable()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 2a: De ontwikkelaar geeft niet aan hoe dik de lijnen van de tabel moeten zijn")]
        public void WhenSetBorderLineWidthIsNotCalled_ThenSaveDefaultBorderLineWidthInTable()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 3: De ontwikkelaar geeft aan hoeveel rijen de tabel moet hebben")]
        public void WhenAddRowsIsCalled_ThenAddGivenRowsToTable()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 3b: De ontwikkelaar geeft niet aan hoeveel rijen de tabel moet hebben")]
        public void WhenAddRowsIsNotCalled_ThenThrowException()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 4: De ontwikkelaar geeft aan welke kolommen een rij moet bevatten")]
        public void WhenAddColumnsIsCalled_ThenAddGivenColumnsToRow()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 4c: De ontwikkelaar geeft geen kolom aan die toegevoegd moet worden aan een rij")]
        public void WhenAddColumnsIsNotCalled_ThenAddEmptyColumnToRow()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 5: De ontwikkelaar geeft aan welke achtergrondkleur een kolom moet bevatten")]
        public void WhenSetBackgroundColorIsCalled_ThenReturnColumnWithGivenBackgroundColor()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 5d: De ontwikkelaar geeft niet aan welke achtergrondkleur het vakje moet hebben")]
        public void WhenSetBackgroundColorIsNotCalled_ThenReturnColumnWithEmptyBackgroundColor()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 6: De ontwikkelaar geeft aan welke maximale breedte de kolom moet zijn")]
        public void WhenSetMaxWidthIsCalled_ThenReturnColumnWithGivenMaxWidth()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 6e: De ontwikkelaar geeft geen maximale breedte voor de kolom")]
        public void WhenSetMaxWidthIsNotCalled_ThenReturnColumnWithCalculatedWidthBasedOnPageDimensions()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Usecase stap 7: De ontwikkelaar geeft aan welk element een kolom moet bevatten ")]
        public void WhenAddElementIsCalled_ThenReturnColumnWithSavedElement()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 7f: De ontwikkelaar geeft niet aan welk element een kolom moet bevatten")]
        public void WhenAddElementIsNotCalled_ThenReturnColumnWithoutElements()
        {

        }

        [Test]
        [Author("Pascal")]
        [Description("Alternatief scenario stap 7g:  De ontwikkelaar geeft een element die te groot voor de maximale breedte van de kolom of paginamarge is")]
        public void WhenAddElementIsCalledWithTooLargeElement_ThenThrowException()
        {

        }
    }
}
