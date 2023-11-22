using PDForge.Document;

namespace PDForge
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