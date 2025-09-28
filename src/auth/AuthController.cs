using System.Net;
using System.Text;
using System.Collections;
using System.Threading.Tasks;

namespace SimpleMDB
{
    public class AuthController
    {
        private readonly IUserService userService;

        public AuthController(IUserService userService)
        {
            this.userService = userService;
        }

        public async Task LandingPageGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string navHtml = $@"
            <nav>
                <ul>
                    <li><a href=""/register"">Register</a></li>
                    <li><a href=""/login"">Login</a></li>
                    <li><a href=""/logout"">Logout</a></li>
                    <li><a href=""/users"">Users</a></li>
                    <li><a href=""/actors"">Actors</a></li>
                    <li><a href=""/movies"">Movies</a></li>
                </ul>
            </nav>
            ";

            string html = HtmlTemplates.Base("SimpleMDB", "Landing Page", navHtml);
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, html);
        }

        public async Task AddGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string formHtml = $@"
            <form method=""post"" action=""/users/add"">
                <label for=""username"">Username:</label><br>
                <input type=""text"" id=""username"" name=""username""><br>
                <label for=""password"">Password:</label><br>
                <input type=""text"" id=""password"" name=""password""><br>
                <label for=""role"">Role:</label><br>
                <input type=""text"" id=""role"" name=""role""><br><br>
                <input type=""submit"" value=""Submit"">
            </form>
            ";

            string html = HtmlTemplates.Base("SimpleMDB", "Add User", formHtml);
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, html);
        }
    }
}
