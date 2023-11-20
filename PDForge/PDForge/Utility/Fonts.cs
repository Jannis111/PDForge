using System;
using SkiaSharp;

namespace PDForge
{
	public static class Fonts
	{

        private static HashSet<string> ValidFonts = new HashSet<string>
        {
            Arial, Calibri, Cambria, Candara, ComicSans, Consolas,
            Corbel, Courier, CourierNew, Georgia, Impact, Lato,
            LucidaConsole, SegoeSD, SegoeUI, Tahoma, TimesNewRoman,
            TimesRoman, Trebuchet, Verdana,
        };

        public static bool IsValidFont(string fontName)
        {
            return ValidFonts.Contains(fontName);
        }

        public const string Arial = "Arial";
        public const string Calibri = "Calibri";
        public const string Cambria = "Cambria";
        public const string Candara = "Candara";
        public const string ComicSans = "Comic Sans MS";
        public const string Consolas = "Consolas";
        public const string Corbel = "Corbel";
        public const string Courier = "Courier";
        public const string CourierNew = "Courier New";
        public const string Georgia = "Georgia";
        public const string Impact = "Impact";
        public const string Lato = "Lato";
        public const string LucidaConsole = "Lucida Console";
        public const string SegoeSD = "Segoe SD";
        public const string SegoeUI = "Segoe UI";
        public const string Tahoma = "Tahoma";
        public const string TimesNewRoman = "Times New Roman";
        public const string TimesRoman = "Times Roman";
        public const string Trebuchet = "Trebuchet MS";
        public const string Verdana = "Verdana";
    }
}
