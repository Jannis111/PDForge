using System.Runtime.CompilerServices;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Document.Interfaces;

namespace PDForgeAPI
{
    public class PDForge
    {
        public static PDF _pdfInstance;

        private PDForge() { }

        public static IPDFBuilder Create()
        {
            _pdfInstance = new PDF();
            return _pdfInstance;
        }

        public static PDF GetCurrentPdfInstance()
        {
            return _pdfInstance;
        }

        public static void Preview(IPDFBuilderBase pdfBuilder)
        {
            
            pdfBuilder.Preview();
        }
    }
}