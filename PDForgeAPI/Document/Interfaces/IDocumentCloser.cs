using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDForgeAPI.Document.Interfaces
{
    public interface IDocumentCloser
    {
        void CloseDocument(SKDocument document);
    }
}
