namespace SimpleMDB;

public class HtmlTemplates
{
    public static string Base(string title, string header, string content)
    {
        return $@"
        <html?
          <head>
            <title>{title}</title>
            <link rel=""icon"" type=""image/x-icon"" href=""favicon.png"">
            <link rel=""strylesheet"" type=""text/css"" href=""styles/main.css"">
            <script type=""text/javascript"" src=""scripts/main.js"" defer></script>
          </head>
          <body>
            <h1>{header}</h1>
            <div>{content}</div>
          </body>
        </html> 
        ";
    }

}