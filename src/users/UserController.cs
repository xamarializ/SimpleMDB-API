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

        // GET /users/view?uid=1
        public async Task ViewAGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int uid = int.TryParse(req.QueryString["uid"], out int u) ? u : 1;

            Result<User> result = await userService.Read(uid);

            if (result.IsValid)
            {
                User user = result.Value!;
                string htmlContent = $@"
                    <a href=""/users/add"">Add new User</a>
                    <table border=""1"">
                        <thead>
                            <tr>
                                <th>Id</th>
                                <th>Username</th>
                                <th>Password</th>
                                <th>Salt</th>
                                <th>Role</th>
                                <th>View</th>
                                <th>Edit</th>
                                <th>Remove</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>{user.Id}</td>
                                <td>{user.Username}</td>
                                <td>{user.Password}</td>
                                <td>{user.Salt}</td>
                                <td>{user.Role}</td>
                                <td><a href=""/users/view?uid={user.Id}"">View</a></td>
                                <td><a href=""/users/edit?uid={user.Id}"">Edit</a></td>
                                <td><a href=""/users/Remove?uid={user.Id}"">Remove</a></td>
                            </tr>
                        </tbody>
                    </table>
                    <div>{message}</div>
                ";

                string content = HtmlTemplates.Base("SimpleMDB", "Users View Page", htmlContent);
                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                options["message"] = result.Error!.Message;
                await HttpUtils.Redirect(req, res, options, "/users");
            }
        }

        // GET /users/add
        public async Task AddGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            string roles = "";

            foreach (var role in Roles.ROLES)
            {
                roles += $@"<option value=""{role}"">{role}</option>";
            }

            string html = $@"
                <form action=""/users/add"" method=""POST"">
                    <label for=""username"">Username</label>
                    <input id=""username"" name=""username"" type=""text"">
                    <label for=""password"">Password</label>
                    <input id=""password"" name=""password"" type=""password"" placeholder=""password"">
                    <label for=""role"">Role</label>
                    <select id=""role"" name=""role"">{roles}</select>
                    <input type=""submit"" value=""Add"">
                </form>
                <div>{message}</div>
            ";

            string content = HtmlTemplates.Base("SimpleMDB", "Users Add Page", html);
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
        }

        // POST /users/add
        public async Task AddPost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            var formData = (NameValueCollection?)options["req.form"] ?? new NameValueCollection();

            string username = formData["username"] ?? "";
            string password = formData["password"] ?? "";
            string role = formData["role"] ?? "";

            Console.WriteLine($"username={username}");

            User newUser = new User(0, username, password, "", role);
            Result<User> result = await userService.Create(newUser);

            if (result.IsValid)
            {
                options["message"] = "User added successfully";
                await HttpUtils.Redirect(req, res, options, "/users");
            }
            else
            {
                options["message"] = result.Error!.Message;
                await HttpUtils.Redirect(req, res, options, "/users/add");
            }
        }

        // GET /users/edit?uid=1
        public async Task EditGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int uid = int.TryParse(req.QueryString["uid"], out int u) ? u : 1;

            Result<User> result = await userService.Read(uid);

            if (!result.IsValid)
            {
                options["message"] = result.Error!.Message;
                await HttpUtils.Redirect(req, res, options, "/users");
                return;
            }

            User user = result.Value!;
            string roles = "";

            foreach (var role in Roles.ROLES)
            {
                string selected = role == user.Role ? "selected" : "";
                roles += $@"<option value=""{role}"" {selected}>{role}</option>";
            }

            string html = $@"
                <form action=""/users/edit?uid={uid}"" method=""POST"">
                    <label for=""username"">Username</label>
                    <input id=""username"" name=""username"" type=""text"" value=""{user.Username}"">
                    <label for=""password"">Password</label>
                    <input id=""password"" name=""password"" type=""password"" value=""{user.Password}"">
                    <label for=""role"">Role</label>
                    <select id=""role"" name=""role"">{roles}</select>
                    <input type=""submit"" value=""Edit"">
                </form>
                <div>{message}</div>
            ";

            string content = HtmlTemplates.Base("SimpleMDB", "Users Edit Page", html);
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
        }

        // POST /users/edit?uid=1
        public async Task EditPost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int uid = int.TryParse(req.QueryString["uid"], out int u) ? u : 1;
            var formData = (NameValueCollection?)options["req.form"] ?? new NameValueCollection();

            string username = formData["username"] ?? "";
            string password = formData["password"] ?? "";
            string role = formData["role"] ?? "";

            User newUser = new User(0, username, password, "", role);

            Result<User> result = await userService.Update(uid, newUser);

            if (result.IsValid)
            {
                options["message"] = "User edited successfully";
                await HttpUtils.Redirect(req, res, options, "/users");
            }
            else
            {
                options["message"] = result.Error!.Message;
                await HttpUtils.Redirect(req, res, options, $"/users/edit?u0id={0}");
            }
        }

        // GET /users
        public async Task ViewAllGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            Result<PagedResult<User>> result = await userService.ReadAll(1, 100);
            if (!result.IsValid)
            {
                await HttpUtils.Redirect(req, res, options, "/");
                return;
            }

            string rows = "";
            foreach (var user in result.Value!.Values)
            {
                rows += $@"
                <tr>
                    <td>{user.Id}</td>
                    <td>{user.Username}</td>
                    <td>{user.Password}</td>
                    <td>{user.Salt}</td>
                    <td>{user.Role}</td>
                    <td><a href=""/users/view?uid={user.Id}"">View</a></td>
                    <td><a href=""/users/edit?uid={user.Id}"">Edit</a></td>
                    <td><a href=""/users/remove?uid={user.Id}"">Remove</a></td>
                </tr>";
            }

            string html = $@"
                <a href=""/users/add"">Add new User</a>
                <table border=""1"">
                    <thead>
                        <tr>
                            <th>Id</th><th>Username</th><th>Password</th><th>Salt</th><th>Role</th><th>View</th><th>Edit</th>
                        </tr>
                    </thead>
                    <tbody>{rows}</tbody>
                </table>";

            string content = HtmlTemplates.Base("SimpleMDB", "All Users", html);
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
        }
        

    // GET /users/remove?uid=1
    
    public async Task RemoveGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int uid = int.TryParse(req.QueryString["uid"], out int u) ? u : 1;

            Result<User> result = await userService.Delete(uid);

           if (result.IsValid)
            {
                options["message"] = "User remove successfully";
                await HttpUtils.Redirect(req, res, options, "/users");
            }
            else
            {
                options["message"] = result.Error!.Message;
                await HttpUtils.Redirect(req, res, options, "/users");
            }
}
    }
}

 

 