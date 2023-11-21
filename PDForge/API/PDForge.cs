using API.Document;
using PDForge.API.Document.Interfaces;

namespace API
{
    public class PDForge
    {

        private PDForge() { }

        public static IPDFBuilder Create()
        {
            var document = new PDF();

            return document;
        }

    }
}