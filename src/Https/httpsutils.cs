using System.IO;
using System.Net;

public static class HttpUtils
{
    public static string ReadRequestBody(HttpListenerRequest request)
    {
        using (var reader = new StreamReader(request.InputStream, request.ContentEncoding))
        {
            return reader.ReadToEnd();
        }
    }
}
