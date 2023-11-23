using PDForgeAPI.Document;
using PDForgeAPI.Document.Interfaces;

namespace PDForgeAPI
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