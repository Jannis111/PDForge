using PDForgeAPI.Document.Pages.Components;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDForgeAPI.Document.Interfaces
{
    public interface IBackgroundBuilder
    {
        void SetBackgroundImage(SKImage image);
        void SetBackgroundColor(string hexCodeColor);

    }
}
