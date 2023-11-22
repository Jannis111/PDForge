using PDForgeAPI.API.Document;
using PDForgeAPI.API.Document.Interfaces;

namespace PDForgeAPI.API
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