using PDForge.Document.Page;

namespace PDForge.Document
{

	public interface IPDFBuilder
	{
		IPDFBuilder SetDocumentName(string name);

		IPDFBuilder SetFilePath(string path);

		IPDFBuilder AddPage(Action<IPageBuilder> action);

		IPDFBuilder SetDimensions(int length, int width, Unit unit);

		IPDFBuilder GeneratePDF();

		IPDFBuilder SetMargins(int margin, Unit unit);

	}
}

