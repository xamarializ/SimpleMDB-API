using System.Net;
// using System.Text;  // duplicate using removed
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using System.Text;

namespace SimpleMDB
{
    public static class HttpUtils
    {
        public static void AddOptions(Hashtable options, string name, string key, string value)
        {
            var prop = (NameValueCollection?)options[name] ?? new NameValueCollection();
            options[name] = prop;
            prop[key] = value;
        }

        public static void AddOptions(Hashtable options, string name, NameValueCollection entries)
        {
            var prop = (NameValueCollection?)options[name] ?? new NameValueCollection();
            options[name] = prop;
            prop.Add(entries);
        }

        public static async Task Respond(HttpListenerRequest req, HttpListenerResponse res, Hashtable options, int statusCode, string html)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(html);
            res.StatusCode = statusCode;
            res.ContentType = "text/html";
            res.ContentLength64 = buffer.Length;
            await res.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            res.OutputStream.Close();
        }

        public static async Task Redirect(HttpListenerRequest req, HttpListenerResponse res, Hashtable options, string location)
        {
            var redirectprops = (NameValueCollection?)options["redirect"] ?? new NameValueCollection();
            var query = new List<string>();
            var append = location.Contains("?") ? "&" : "?";

            foreach (var key in redirectprops.AllKeys)
            {
                query.Add($"{HttpUtility.UrlEncode(key)}={HttpUtility.UrlEncode(redirectprops[key])}");
            }

            res.Redirect(location + append + string.Join("&", query));
            res.Close();
            await Task.CompletedTask;
        }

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
        
        public static async Task<string> ReadRequestBody(HttpListenerRequest req)
        {
            using var sr = new StreamReader(req.InputStream, req.ContentEncoding ?? Encoding.UTF8);
            return await sr.ReadToEndAsync();
        }
        public static readonly NameValueCollection SUPPORTED_IANA_MIME_TYPES = new()
        {
            {".css", "text/css"},
            {".js", "text/javascript"},
        };

    public static async Task ServeStaticFile(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string fileName = req.Url!.AbsolutePath ?? "";
            string filePath = Path.Combine(Environment.CurrentDirectory, "static", fileName.Trim('/', '\\'));
            string fullPath = Path.GetFullPath(filePath);

            if (File.Exists(fullPath))
            {
                string ext = Path.GetExtension(fullPath); // keep leading dot to match SUPPORTED_IANA_MIME_TYPES
                string type = SUPPORTED_IANA_MIME_TYPES[ext] ?? "application/octet-stream";
                using var fs = File.OpenRead(fullPath);

                res.StatusCode = (int)HttpStatusCode.OK;
                res.ContentType = type;

                res.ContentLength64 = fs.Length;
                await fs.CopyToAsync(res.OutputStream);
                res.Close();
            }
        }
    }

}
