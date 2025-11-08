using System.Net;
using System.Text;
using System.Collections;
using System.Collections.Specialized;
using System.Threading.Tasks;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class UserController
    {
        private readonly IUserService userService;

        public UserController(IUserService userService)
        {
            this.userService = userService;
        }

        public async Task ViewUsersGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int page = int.TryParse(req.QueryString["page"], out int p) ? p : 1;
            int size = int.TryParse(req.QueryString["size"], out int s) ? s : 5;

            Result<PagedResult<User>> result = await userService.ReadAll(page, size);

            if (result.IsValid)
            {
                PagedResult<User> pagedResult = result.Value!;
                List<User> users = pagedResult.Values;
                int userCount = pagedResult.TotalCount;

                string html = UserHtmlTemplates.ViewAllUsersGet(users, userCount, page, size);
                string content = HtmlTemplates.Base("SimpleMDB", "Users View All Page", html, message);

                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/");
            }
        }

        public async Task AddUserGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string username = req.QueryString["username"] ?? "";
            string role = req.QueryString["role"] ?? "";
            string message = req.QueryString["message"] ?? "";

            string html = UserHtmlTemplates.AddUserGet(username, role);
            string content = HtmlTemplates.Base("SimpleMDB", "Users Add Page", html, message);
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
        }

        public async Task AddUserPost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            var formData = (NameValueCollection?)options["req.form"] ?? new NameValueCollection();
            string username = formData["username"] ?? "";
            string password = formData["password"] ?? "";
            string role = formData["role"] ?? "";
            float rating = float.TryParse(formData["rating"], out float r) ? r : 0f;

            var newUser = new User(0, username, password, role, rating);

            Result<User> result = await userService.Create(newUser);

            if (result.IsValid)
            {
                HttpUtils.AddOptions(options, "redirect", "message", "User added successfully!");
                await HttpUtils.Redirect(req, res, options, "/users");
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                HttpUtils.AddOptions(options, "redirect", "username", username);
                HttpUtils.AddOptions(options, "redirect", "role", role);
                await HttpUtils.Redirect(req, res, options, "/users/add");
            }
        }

        public async Task EditUserGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int uid = int.TryParse(req.QueryString["uid"], out int u) ? u : 1;

            Result<User> result = await userService.Read(uid);

            if (result.IsValid)
            {
                User user = result.Value!;
                string html = UserHtmlTemplates.EditGet(uid, user);
                string content = HtmlTemplates.Base("SimpleMDB", "Users Edit Page", html, message);
                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                await HttpUtils.Redirect(req, res, options, "/");
            }
        }

        public async Task ViewUserGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int uid = int.TryParse(req.QueryString["uid"], out int u) ? u : 1;

            Result<User> result = await userService.Read(uid);

            if (result.IsValid)
            {
                User user = result.Value!;
                string html = UserHtmlTemplates.ViewUserGet(user);
                string content = HtmlTemplates.Base("SimpleMDB", "Users View Page", html, message);

                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/users");
            }
        }

        public async Task EditUserPost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int uid = int.TryParse(req.QueryString["uid"], out int u) ? u : -1;
            var formData = (NameValueCollection?)options["req.form"] ?? new NameValueCollection();

            string username = formData["username"] ?? "";
            string password = formData["password"] ?? "";
            string role = formData["role"] ?? "";
            float rating = float.TryParse(formData["rating"], out float r) ? r : 0f;

            var user = new User(uid, username, password, role, rating);

            Result<User> result = await userService.Update(uid, user);

            if (result.IsValid)
            {
                HttpUtils.AddOptions(options, "redirect", "message", "User edited successfully");
                await HttpUtils.Redirect(req, res, options, "/users");
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, $"/users/edit?uid={uid}"); // keep uid in query
            }
        }

        public async Task RemoveUserPost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int uid = int.TryParse(req.QueryString["uid"], out int u) ? u : -1;

            Result<User> result = await userService.Delete(uid);

            if (result.IsValid)
            {
                HttpUtils.AddOptions(options, "redirect", "message", "User removed successfully");
                await HttpUtils.Redirect(req, res, options, "/users");
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/users");
            }
        }
    }
}
