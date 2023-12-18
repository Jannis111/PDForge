using PDForgeAPI.Document.Pages.Elements.Interfaces;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber;

public static class Style 
{
    public class OnlyNumber : PageNumberStyle
    {
        public PageNumber CreatePageNumberObject(int pageNr, Action<ITextBuilder> textConfiguration)
        {
            var text = CreatePageNumberString(pageNr);
            PageNumber pageNumber = new PageNumber(pageNr);
            
            pageNumber.AddPageNumberText(text, textConfiguration);
            
            return pageNumber;
        }

        private string CreatePageNumberString(int pagenr)
        {
            return pagenr.ToString(); 
        }
    }
    
    
    public class RomanNumber : PageNumberStyle
    {
        public PageNumber CreatePageNumberObject(int pageNr, Action<ITextBuilder> textConfiguration)
        {
            var text = CreatePageNumberString(pageNr);
            PageNumber pageNumber = new PageNumber(pageNr);
            
            pageNumber.AddPageNumberText(text, textConfiguration);
            
            return pageNumber;
        }

        private string CreatePageNumberString(int pagenr)
        {
            return ConvertToRoman(pagenr);
        }
        
        private string ConvertToRoman(int number)
        {
            if (number < 1 || number > 3999)
            {
                throw new ArgumentOutOfRangeException("Number should be between 1 and 3999 inclusive.");
            }

            int[] arabicValues = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            string[] romanNumerals = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

            List<string> result = new List<string>();

            for (int i = 0; i < arabicValues.Length; i++)
            {
                while (number >= arabicValues[i])
                {
                    result.Add(romanNumerals[i]);
                    number -= arabicValues[i];
                }
            }

            return string.Join("", result);
        }
    }
    
    public class OnlyNumberInBrackets : PageNumberStyle
    {
        public PageNumber CreatePageNumberObject(int pageNr, Action<ITextBuilder> textConfiguration)
        {
            var text = CreatePageNumberString(pageNr);
            PageNumber pageNumber = new PageNumber(pageNr);
            
            pageNumber.AddPageNumberText(text, textConfiguration);
            
            return pageNumber;
        }

        private string CreatePageNumberString(int pagenr)
        {
            return $"({pagenr})";
        }
    }
    
    
    public class NumberWrittenOut : PageNumberStyle
    {
        public PageNumber CreatePageNumberObject(int pageNr, Action<ITextBuilder> textConfiguration)
        {
            var text = CreatePageNumberString(pageNr);
            PageNumber pageNumber = new PageNumber(pageNr);
            
            pageNumber.AddPageNumberText(text, textConfiguration);
            
            return pageNumber;
        }

        private string CreatePageNumberString(int pagenr)
        {
            return "Page " + pagenr.ToString(); 
        }
    }
    
    
    
    
}