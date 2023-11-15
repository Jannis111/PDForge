namespace PDForge.Document.Page
{
	public interface IPageBuilder
	{

		IPageBuilder SetMargins(int margin, Unit unit);

		IPageBuilder CalculateMargin(int margin, Unit unit);

	}
}

