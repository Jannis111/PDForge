using System;
using PDForge.Document.Components;
using PDForge.Document.Page;
using PDForge.Elements;
using SkiaSharp;

namespace PDForge.Document.Page
{

    public class Page : IPageBuilder
    {
        private int number;

        private SKCanvas page;

        private Background background = new();
        private List<(Text text, SKPoint position)> texts; // NIEUW

        public Page(SKCanvas page)
        {
            page.Clear(0);
            this.page = page;
            texts = new List<(Text, SKPoint)>(); // NIEUW

        
        }

        public IPageBuilder AddText(string text, Action<ITextBuilder> configureText) // NIEUW
        {
            var newText = new Text(text);
            configureText(newText);

            // Example position, you can modify this to position your text as needed
            var position = new SKPoint(0, 0);

            texts.Add((newText, position));
            return this;

        }

        public IPageBuilder DrawText(IPageBuilder page) // NIEUW
        {
            
            
            foreach (var (text, position) in texts)
            {
                text.Draw(GetCanvas(), position);
            }
            return this;
        }

        public SKCanvas GetCanvas()
        {
            return page;
        }
   
    }
}

