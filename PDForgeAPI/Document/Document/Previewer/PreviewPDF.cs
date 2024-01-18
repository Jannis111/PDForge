using PDForgeAPI.Document.Document.Previewer.Interfaces;

namespace PDForgeAPI.Document.Document.Previewer
{
    internal class PreviewPDF : IPreviewPDFBuilder
    {
        // The URL that the previewer is listening on
        readonly string previewerURL = "http://localhost:80/PDForge/preview";

        public async void PostStreamToPreviewer(string filePath)
        {
            using (HttpClient httpClient = new HttpClient())
            {
                using (var requestContent = new MultipartFormDataContent())
                {
                    // Add the PDF file to the request
                    using (var fileStream = File.OpenRead(filePath))
                    {
                        requestContent.Add(new StreamContent(fileStream), "file", Path.GetFileName(filePath));

                        // Send the request to the previewer
                        using (var response = await httpClient.PostAsync(previewerURL, requestContent))
                        {
                            await CheckResponse(response);
                        }
                    }

                }
            }

            // Delete the temp file after it has been added to the request
            File.Delete(filePath);
        }

        private async Task CheckResponse(HttpResponseMessage response)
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

