using SimpleHttp;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading;

namespace PDForgeAPI.Preview.Webserver
{
    internal class PreviewerWebserver
    {
        private static int port = 80;
        private static string route = "/PDForge/preview";
        private static Stream content;




        public static void Start()
        {
            Route.Add(route, (req, res, props) =>
            {
                HandleRequest(req, res, props);
            });

            Route.Add(route, async (req, res, props) =>
            {
                HandleRequest(req, res, props);
            }, "POST");

            HttpServer.ListenAsync(
                    port,
                    CancellationToken.None,
                    Route.OnHttpRequestAsync
                )
                .Wait();
        }

        private static void HandleRequest(HttpListenerRequest req, HttpListenerResponse res, Dictionary<string, string> props)
        {
            switch (req.HttpMethod)
            {
                case "GET":
                    res.AsText("This is the preview page, use the PDForge API to preview a PDF file using the 'preview()' method");
                    break;

                case "POST":
                    // Check if the request has content
                    if (req.ContentLength64 > 0)
                    {
                        // Read the stream from the request
                        using (Stream requestStream = req.InputStream)
                        {
                            content = requestStream;
                        }

                        res.AsText($"The following stream was submitted to the previewer: {content.ToString()}");
                    }
                    else
                    {
                        res.StatusCode = 400;
                        res.AsText("Bad Request: No content in the POST request.");
                    }
                    break;

                default:
                    res.StatusCode = 405;
                    res.AsText("Method Not Allowed: Only GET and POST requests are allowed.");
                    break;
            }
        }
    }
}
