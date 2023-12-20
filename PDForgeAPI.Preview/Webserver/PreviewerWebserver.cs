using SimpleHttp;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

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
                res.AsText("This is the preview page, use the PDForge API to preview a PDF file using the 'preview()' method");
            });

            Route.Add(route, async (req, res, props) =>
            {
                if (req.HttpMethod == "POST")
                {
                    // Check if the request has content
                    if (req.ContentLength64 > 0)
                    {
                        // Read the stream from the request
                        using (Stream requestStream = req.InputStream)
                        {
                            content = requestStream;

                            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                            // Generate a unique temporary file name
                            string tempFileName = Path.Combine(desktopPath, Path.GetRandomFileName());

                            // Create an empty temporary file
                            using (FileStream fs = File.Create(tempFileName))
                            {
                                // You can leave the file stream empty for an empty file
                            }
                        }

                        res.AsText($"The following stream was submitted to the previewer: {content.ToString()}");
                    }
                    else
                    {
                        res.StatusCode = 400;
                        res.AsText("Bad Request: No content in the POST request.");
                    }
                }
                else
                {
                    res.AsText("This is the preview page, use the PDForge API to preview a PDF file using the 'preview()' method");
                }
            }, "POST");

            HttpServer.ListenAsync(
                    port,
                    CancellationToken.None,
                    Route.OnHttpRequestAsync
                )
                .Wait();
        }

        public static void Start(string url)
        {
            using (HttpListener listener = new HttpListener())
            {
                listener.Prefixes.Add(url);

                Console.WriteLine($"Listening on {url}");

                listener.Start();

                // Start a separate thread to handle incoming requests
                ThreadPool.QueueUserWorkItem((state) =>
                {
                    while (listener.IsListening)
                    {
                        try
                        {
                            HttpListenerContext context = listener.GetContext();
                            HandleRequest(context);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                    }
                });

                // Press Enter to stop the server
                Console.WriteLine("Press Enter to stop the server");
                Console.ReadLine();

                listener.Stop();
            }
        }

        static async Task HandleRequest(HttpListenerContext context)
        {
            try
            {
                // Only listen to POST request
                if (context.Request.HttpMethod == "POST")
                {
                    using Stream body = context.Request.InputStream;
                    using StreamReader reader = new StreamReader(body, context.Request.ContentEncoding);
                    string requestBody = await reader.ReadToEndAsync();

                    // Save the content to a variable
                    content = new MemoryStream(Encoding.UTF8.GetBytes(requestBody));

                    // Respond with a success status code (200 OK)
                    context.Response.StatusCode = (int)HttpStatusCode.OK;
                    context.Response.Close();
                }
                else
                {
                    // Respond with a method not allowed status code (405 Method Not Allowed)
                    context.Response.StatusCode = (int)HttpStatusCode.MethodNotAllowed;
                    context.Response.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"The following error occurred while handling the request: {ex.Message}");

                // Respond with an internal server error status code (500 Internal Server Error)
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.Close();
            }
        }
    }
}
