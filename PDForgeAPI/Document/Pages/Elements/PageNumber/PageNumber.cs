using PDForgeAPI.Document.Pages.Elements.Interfaces;
using PDForgeAPI.Utility;
using SkiaSharp;

namespace PDForgeAPI.Document.Pages.Elements.PageNumber;

public class PageNumber : IPageNumberBuilder, Element
{
    internal int pageNr;
    internal Text pageNumberText;

    public PageNumber(int pageNr)
    {
        this.pageNr = pageNr;
    }

    public IPageNumberBuilder AddPageNumberText(string text, Action<ITextBuilder> textConfiguration)
    {
        var pageNumberText = new Text(text);
        pageNumberText.SetAlignment(Alignment.Center);
        textConfiguration(pageNumberText);
        this.pageNumberText = pageNumberText;
        return this;
    }

    public void Draw(SKCanvas canvas, float lastYPosition, float margin)
    {
        pageNumberText.Draw(canvas, lastYPosition, margin);

    }

    public void Draw(SKCanvas canvas, SKRect container)
    {
        pageNumberText.Draw(canvas, container);
    }

    public float GetLastY()
    {
        return pageNumberText.GetLastY();
    }

    public float CalculateHeight(float width)
    {
        return pageNumberText.CalculateHeight(width);
    }

    public float Render(SKCanvas canvas, float currentVerticalPosition, float margin)
    {
        var tempPosition = canvas.LocalClipBounds.Height - margin;
        SKPoint sKPoint1 = new SKPoint(0, tempPosition);
        SKPoint sKPoint2 = new SKPoint(canvas.LocalClipBounds.Width, tempPosition);
        SKPaint paint = new SKPaint();

        // Set the color to red
        paint.Color = SKColors.Red;

        // Optionally, set other attributes like stroke width
        paint.StrokeWidth = 2.0f; // Set the stroke width to 2 pixels

        canvas.DrawLine(sKPoint1, sKPoint2, paint);
        Draw(canvas, tempPosition, margin);
        return currentVerticalPosition;
    }
}