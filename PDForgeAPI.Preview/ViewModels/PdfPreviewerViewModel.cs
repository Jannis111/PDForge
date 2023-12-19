using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using Avalonia.Media.Imaging;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Preview.Helpers;
using ReactiveUI;

namespace PDForgeAPI.Preview.ViewModels;

public class PdfPreviewerViewModel : ViewModelBase
{
    public event PropertyChangedEventHandler PropertyChanged;

    
    private Bitmap _pdfPreview;
    public Bitmap PdfPreview
    {
        get => _pdfPreview;
        set => SetAndRaise(ref _pdfPreview, value);
    }

    public PdfPreviewerViewModel(PDF pdfBuilder)
    {
        pdfBuilder.OnPdfReadyForPreview += RefreshPreview;
    }

    private void RefreshPreview(Stream pdfStream)
    {
        // Logic to convert the PDF stream to a Bitmap and update PdfPreview
        PdfHelper.RenderPdfToBitmap("/Users/frejkeyser/Documents/ISLP_website.pdf");
    }

    protected bool SetAndRaise<T>(ref T field, T newValue, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, newValue))
        {
            return false;
        }

        field = newValue;
        OnPropertyChanged(propertyName);
        return true;
    }
    
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}