using Avalonia.Media.Imaging;
using PDForgeAPI.Preview.Helpers;
using System.IO;

namespace PDForgeAPI.Preview.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private static Bitmap pdfPreview;

    /*
    public event PropertyChangedEventHandler PropertyChanged;

    private Bitmap _pdfPreview;
    public Bitmap PdfPreview
    {
        get => _pdfPreview;
        set
        {
            _pdfPreview = value;
            OnPropertyChanged(nameof(PdfPreview));
        }
    }
    
    
    public MainWindowViewModel()
    {
        var pdf = PDForge.GetCurrentPdfInstance();
        if (pdf != null)
        {
            pdf.OnPdfReadyForPreview += RefreshPreview; // Correct event subscription
        }
    }

    / private void RefreshPreview(Stream pdfStream)
    // {
    //     // Logic to convert the PDF stream to a Bitmap and update PdfPreview
    //     PdfHelper.RenderPdfToBitmap("/Users/frejkeyser/Documents/ISLP_website.pdf");
    // }
    
    private void RefreshPreview(Stream pdfStream)
    {
        Console.WriteLine("RefreshPreview called");
        PdfPreview = PdfHelper.MockRenderPdfToBitmap(pdfStream);
    }
    
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    */

    public static void RefreshPreview(Stream pdf)
    {
        //Logic to convert the PDF stream to a Bitmap and update PdfPreview
        pdfPreview = PdfHelper.RenderPdfToBitmap(pdf);
    }

}