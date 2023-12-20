using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDForgeAPI.Document.Document.Previewer.Interfaces
{
    internal interface IPreviewPDFBuilder
    {
        public void PostStreamToPreviewer(Stream previewStream);
    }
}
