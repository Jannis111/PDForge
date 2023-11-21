using PDForge.Elements;

namespace PDForge.Document.Page
{
	public interface IPageBuilder
	{

        void AddText(string text, Action<ITextBuilder> configureText);
    }
}

