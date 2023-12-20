using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using PDForgeAPI.Document;
using PDForgeAPI.Document.Document.Interfaces;
using PDForgeAPI.Preview.Helpers;
using ReactiveUI;

namespace PDForgeAPI.Preview.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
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
    
    private async void ConnectToServer()
{
    try
    {
        var client = new TcpClient("localhost", 8000);
        var stream = client.GetStream();

        while (true)
        {
            // Assuming the server sends the size of the PDF first
            byte[] sizeBuffer = new byte[4];
            await stream.ReadAsync(sizeBuffer, 0, 4);
            int size = BitConverter.ToInt32(sizeBuffer, 0);

            byte[] pdfBuffer = new byte[size];
            int bytesRead = await stream.ReadAsync(pdfBuffer, 0, size);

            using var pdfStream = new MemoryStream(pdfBuffer);

            Dispatcher.UIThread.InvokeAsync(() =>
            {
                RefreshPreview(pdfStream);
            });
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error in ConnectToServer: {ex.Message}");
        // Optionally handle reconnection or notify the user of the error
    }
}

    
    public MainWindowViewModel()
    {
        // var pdf = PDForge.GetCurrentPdfInstance();
        // if (pdf != null)
        // {
        //     pdf.OnPdfReadyForPreview += RefreshPreview; // Correct event subscription
        // }
        ConnectToServer();
    }

    // private void RefreshPreview(Stream pdfStream)
    // {
    //     // Logic to convert the PDF stream to a Bitmap and update PdfPreview
    //     PdfHelper.RenderPdfToBitmap("/Users/frejkeyser/Documents/ISLP_website.pdf");
    // }

    
    
    private void RefreshPreview(Stream pdfStream)
    {
        Console.WriteLine("RefreshPreview called");
        PdfPreview = PdfHelper.MockRenderPdfToBitmap();
    }
    
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
}