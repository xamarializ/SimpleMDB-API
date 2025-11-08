using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using SimpleMDB.shared;
using System.Collections;

namespace SimpleMDB
{
    public class UsersApiController
    {
        private readonly IUserService userService;

        public UsersApiController(IUserService userService)
        {
            this.userService = userService;
        }

        // ✅ GET /api/v1/users?page=1&size=5
        public async Task GetAll(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int page = int.TryParse(req.QueryString["page"], out int p) ? p : 1;
            int size = int.TryParse(req.QueryString["size"], out int s) ? s : 5;

            var result = await userService.ReadAll(page, size);

            if (result.IsValid)
                await WriteJson(res, result.Value!);
            else
                await WriteError(res, result.Error?.Message ?? "Failed to fetch users", 400);
        }

        // ✅ GET /api/v1/users/view?uid=1
        public async Task GetById(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            if (!int.TryParse(req.QueryString["uid"], out int uid))
            {
                await WriteError(res, "Invalid user ID", 400);
                return;
            }

            var result = await userService.Read(uid);

            if (result.IsValid)
                await WriteJson(res, result.Value!);
            else
                await WriteError(res, result.Error?.Message ?? "User not found", 404);
        }

        // ✅ POST /api/v1/users/add
        public async Task Create(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            try
            {
                using var reader = new StreamReader(req.InputStream);
                string body = await reader.ReadToEndAsync();
                var user = JsonSerializer.Deserialize<User>(body);

                if (user == null)
                {
                    await WriteError(res, "Invalid JSON", 400);
                    return;
                }

                var result = await userService.Create(user);
                if (result.IsValid)
                    await WriteJson(res, result.Value!, 201);
                else
                    await WriteError(res, result.Error?.Message ?? "Failed to create user", 400);
            }
            catch (Exception ex)
            {
                await WriteError(res, ex.Message, 500);
            }
        }

        // ✅ PUT /api/v1/users/edit?uid=1
        public async Task Update(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            if (!int.TryParse(req.QueryString["uid"], out int uid))
            {
                await WriteError(res, "Invalid user ID", 400);
                return;
            }

            try
            {
                using var reader = new StreamReader(req.InputStream);
                string body = await reader.ReadToEndAsync();
                var user = JsonSerializer.Deserialize<User>(body);

                if (user == null)
                {
                    await WriteError(res, "Invalid JSON", 400);
                    return;
                }

                var result = await userService.Update(uid, user);

                if (result.IsValid)
                    await WriteJson(res, result.Value!);
                else
                    await WriteError(res, result.Error?.Message ?? "Failed to update user", 400);
            }
            catch (Exception ex)
            {
                await WriteError(res, ex.Message, 500);
            }
        }

        // ✅ DELETE /api/v1/users/remove?uid=1
        public async Task Delete(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            if (!int.TryParse(req.QueryString["uid"], out int uid))
            {
                await WriteError(res, "Invalid user ID", 400);
                return;
            }

            var result = await userService.Delete(uid);

            if (result.IsValid)
                await WriteJson(res, new { message = "User deleted successfully" });
            else
                await WriteError(res, result.Error?.Message ?? "Failed to delete user", 400);
        }

        // Helpers
        private static async Task WriteJson(HttpListenerResponse res, object data, int status = 200)
        {
            string json = JsonSerializer.Serialize(data);
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(json);

            res.ContentType = "application/json";
            res.StatusCode = status;
            await res.OutputStream.WriteAsync(buffer);
            res.Close();
        }

        private static async Task WriteError(HttpListenerResponse res, string message, int status)
        {
            await WriteJson(res, new { error = message }, status);
        }
    }
}
