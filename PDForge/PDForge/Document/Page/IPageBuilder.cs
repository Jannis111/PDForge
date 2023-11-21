using PDForge.Elements;
using SkiaSharp;

namespace PDForge.Document.Page
{
	public interface IPageBuilder
	{

        IPageBuilder AddText(string text, Action<ITextBuilder> configureText);

        IPageBuilder DrawText(IPageBuilder pageBuilder);
    }
}

