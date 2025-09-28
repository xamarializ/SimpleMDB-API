using System.Net;
using System.Text;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Threading.Tasks;
using System.Web;

namespace SimpleMDB
{
    public static class HttpUtils
    {
        // Envía una respuesta HTML al cliente
        public static async Task Respond(HttpListenerRequest req, HttpListenerResponse res, Hashtable options, int statusCode, string html)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(html);
            res.StatusCode = statusCode;
            res.ContentType = "text/html";
            res.ContentLength64 = buffer.Length;
            await res.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            res.OutputStream.Close();
        }

        // Redirige al cliente a otra URL con mensaje opcional
        public static async Task Redirect(HttpListenerRequest req, HttpListenerResponse res, Hashtable options, string location)
        {
            string message = (string?)options["message"] ?? "";
            string query = string.IsNullOrWhiteSpace(message) ? "" : "?message=" + HttpUtility.UrlEncode(message);

            res.Redirect(location + query);
            res.Close();

            await Task.CompletedTask;
        }

        // Middleware para leer datos de formulario POST
        public static async Task ReadRequestFormData(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string? type = req.ContentType;

            if (!string.IsNullOrWhiteSpace(type) && type.StartsWith("application/x-www-form-urlencoded"))
            {
                using var sr = new StreamReader(req.InputStream, Encoding.UTF8);
                string body = await sr.ReadToEndAsync();
                var formData = HttpUtility.ParseQueryString(body);

                options["req.form"] = formData;
            }
        }
    }
}
