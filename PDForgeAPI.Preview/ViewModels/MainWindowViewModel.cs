using Avalonia.Media.Imaging;
using PDForgeAPI.Preview.Helpers;
using System.ComponentModel;
using System.IO;

namespace PDForgeAPI.Preview.ViewModels
{
    public class MainWindowViewModel : ViewModelBase, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Bitmap _pdfPreview;
        public Bitmap pdfPreview
        {
            get { return _pdfPreview; }
            set
            {
                _pdfPreview = value;
                OnPropertyChanged(nameof(pdfPreview));
            }
        }

        private string _textPreview = "This is the preview page, use the PDForge API to preview a PDF file using the 'preview()' method";
        public string textPreview
        {
            get { return _textPreview; }
            set
            {
                _textPreview = value;
                OnPropertyChanged(nameof(textPreview));
            }
        }

        public void RefreshPreview(Stream pdf)
        {
            // Logic to convert the PDF stream to a Bitmap and update pdfPreview
            pdfPreview = PdfHelper.RenderPdfToBitmap(pdf);
            textPreview = RefreshText();
        }

        public string RefreshText()
        {
            if (pdfPreview == null)
            {
                return "This is the preview page, use the PDForge API to preview a PDF file using the 'preview()' method";
            }
            return null;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
