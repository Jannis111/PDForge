using PDForgeAPI.Preview.ViewModels;
using SimpleHttp;
using System;
using System.IO;
using System.Net;
using System.Threading;

namespace PDForgeAPI.Preview.Webserver
{
    internal static class PreviewerWebserver
    {
        private static readonly int port = 80;
        private static readonly string route = "/PDForge/preview";
        public static MainWindowViewModel viewObject;

        public static void Start()
        {
            Route.Add(route, (req, res, props) =>
            {
                HandleRequest(req, res);
            });

            Route.Add(route, (req, res, props) =>
            {
                HandleRequest(req, res);
            }, "POST");

            HttpServer.ListenAsync(
                    port,
                    CancellationToken.None,
                    Route.OnHttpRequestAsync
                )
                .Wait();
        }

        private static void HandleRequest(HttpListenerRequest req, HttpListenerResponse res)
        {
            switch (req.HttpMethod)
            {
                case "GET":
                    res.AsText("This is the preview page, use the PDForge API to preview a PDF file using the 'preview()' method");
                    break;

                case "POST":
                    // Check if the request has content
                    if (req.HasEntityBody)
                    {
                        Stream body = req.InputStream;

                        // Read the stream into a byte array
                        using (MemoryStream ms = new MemoryStream())
                        {
                            body.CopyTo(ms);


                            /* SAVE THE CONTENT TO DESKTOP FOR TESTING PURPOSES */

                            string desktopPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "uploaded_file.pdf");
                            File.WriteAllBytes(desktopPath, ms.ToArray());

                            viewObject.RefreshPreview(ms);
                        }

                        res.AsText($"The stream was submitted to the previewer");
                    }
                    else
                    {
                        res.StatusCode = 400;
                        res.AsText("Bad Request: No content in the POST request.");
                    }
                    break;
            }
        }
    }
}
