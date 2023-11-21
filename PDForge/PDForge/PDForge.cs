using PDForge.Document;

namespace PDForge
{
    public class PDForge2
    {

        private PDForge2() { }

        public static IPDFBuilder Create()
        {
            var document = new PDF();

            return document;
        }

    }
}