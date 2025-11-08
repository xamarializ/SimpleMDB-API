using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using SimpleMDB.shared;
using System.Collections;

namespace SimpleMDB
{
    public class AuthApiController
    {
        private readonly IUserService userService;

        public AuthApiController(IUserService userService)
        {
            this.userService = userService;
        }

        //POST /api/v1/auth/register
        public async Task Register(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            try
            {
                using var reader = new StreamReader(req.InputStream);
                string body = await reader.ReadToEndAsync();
                var data = JsonSerializer.Deserialize<Dictionary<string, string>>(body);

                if (data == null || !data.ContainsKey("username") || !data.ContainsKey("password") || !data.ContainsKey("cpassword"))
                {
                    await WriteError(res, "Missing username, password, or cpassword", 400);
                    return;
                }

                string username = data["username"];
                string password = data["password"];
                string cpassword = data["cpassword"];

                if (password != cpassword)
                {
                    await WriteError(res, "Passwords do not match", 400);
                    return;
                }

                var newUser = new User { Id = 0, Username = username, Password = password, Role = "" };
                var result = await userService.Create(newUser);

                if (result.IsValid)
                    await WriteJson(res, new { message = "User registered successfully", user = result.Value }, 201);
                else
                    await WriteError(res, result.Error?.Message ?? "Error creating user", 400);
            }
            catch (Exception ex)
            {
                await WriteError(res, ex.Message, 500);
            }
        }

        //POST /api/v1/auth/login
        public async Task Login(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            try
            {
                using var reader = new StreamReader(req.InputStream);
                string body = await reader.ReadToEndAsync();
                var data = JsonSerializer.Deserialize<Dictionary<string, string>>(body);

                if (data == null || !data.ContainsKey("username") || !data.ContainsKey("password"))
                {
                    await WriteError(res, "Missing username or password", 400);
                    return;
                }

                string username = data["username"];
                string password = data["password"];

                var result = await userService.GetToken(username, password);

                if (result.IsValid)
                {
                    string token = result.Value!;
                    res.AddHeader("Authorization", $"Bearer {token}");
                    res.AppendCookie(new Cookie("token", token, "/"));

                    await WriteJson(res, new { message = "Login successful", token = token });
                }
                else
                {
                    await WriteError(res, result.Error?.Message ?? "Invalid credentials", 401);
                }
            }
            catch (Exception ex)
            {
                await WriteError(res, ex.Message, 500);
            }
        }

        //POST /api/v1/auth/logout
        public async Task Logout(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            res.AddHeader("Set-Cookie", "token=; Max-Age=0; Path=/");
            await WriteJson(res, new { message = "User logged out successfully" });
        }

        // GET /api/v1/auth/check
        public async Task CheckAuth(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string token = req.Headers["Authorization"]?.Replace("Bearer ", "") ?? req.Cookies["token"]?.Value ?? "";
            var result = await userService.ValidateToken(token);

            if (result.IsValid)
                await WriteJson(res, new { message = "Token valid", claims = result.Value });
            else
                await WriteError(res, result.Error?.Message ?? "Invalid or expired token", 401);
        }

        //GET /api/v1/auth/check-admin
        public async Task CheckAdmin(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string token = req.Headers["Authorization"]?.Replace("Bearer ", "") ?? req.Cookies["token"]?.Value ?? "";
            var result = await userService.ValidateToken(token);

            if (result.IsValid)
            {
                var claims = result.Value!;
                if (claims["role"] == Roles.ADMIN)
                    await WriteJson(res, new { message = "Admin access granted", claims });
                else
                    await WriteError(res, "You must be an admin to access this endpoint", 403);
            }
            else
            {
                await WriteError(res, result.Error?.Message ?? "Invalid or expired token", 401);
            }
        }

        // Helpers
        private static async Task WriteJson(HttpListenerResponse res, object data, int statusCode = 200)
        {
            string json = JsonSerializer.Serialize(data);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(json);
            res.ContentType = "application/json";
            res.StatusCode = statusCode;
            await res.OutputStream.WriteAsync(buffer);
            res.Close();
        }

        private static async Task WriteError(HttpListenerResponse res, string message, int statusCode)
        {
            await WriteJson(res, new { error = message }, statusCode);
        }
    }
}
