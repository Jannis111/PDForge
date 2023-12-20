using PDForgeAPI.Document.Document.Previewer.Interfaces;

namespace PDForgeAPI.Document.Document.Previewer
{
    internal class PreviewPDF : IPreviewPDFBuilder
    {
        // The URL that the previewer is listening on
        readonly string previewerURL = "http://localhost:80/PDForge/preview";

        public async void PostStreamToPreviewer(Stream previewStream)
        {
            using HttpClient httpClient = new HttpClient();
            using StreamContent fileContent = new StreamContent(previewStream);
            using MultipartFormDataContent formData = new MultipartFormDataContent();
            formData.Add(fileContent, "PDF", "document.pdf");

            try
            {
                // Send the POST request to the API
                HttpResponseMessage response = await httpClient.PostAsync(previewerURL, formData);
                CheckResponse(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"The following error occurred while uploading the PDF file to the previewer: {ex.Message}");
            }
        }

        private void CheckResponse(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("The PDF file was successfully uploaded to the previewer application!");
            }
            else
            {
                Console.WriteLine($"The following error occurred while uploading the PDF file to the previewer: {response.StatusCode} - {response.ReasonPhrase}");
            }
        }
    }
}

