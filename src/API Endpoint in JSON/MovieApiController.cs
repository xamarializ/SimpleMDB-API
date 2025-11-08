using System.Net;
using System.Text.Json;
using SimpleMDB.shared;
using System.Collections;


namespace SimpleMDB
{
    public class MoviesApiController
    {
        private readonly IMovieService movieService;

        public MoviesApiController(IMovieService movieService)
        {
            this.movieService = movieService;
        }

        // ✅ GET /api/v1/movies?page=1&size=5

        public async Task GetAll(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int page = int.TryParse(req.QueryString["page"], out int p) ? p : 1;
            int size = int.TryParse(req.QueryString["size"], out int s) ? s : 5;

            Result<PagedResult<Movie>> result = await movieService.ReadAll(page, size);
            if (result.IsValid)
                await WriteJson(res, result.Value!);
            else
                await WriteError(res, result.Error!.Message, 400);
        }

        // ✅ GET /api/v1/movies/view?mid=1
        public async Task GetById(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            if (!int.TryParse(req.QueryString["mid"], out int id))
            {
                await WriteError(res, "Invalid movie ID", 400);
                return;
            }

            Result<Movie> result = await movieService.Read(id);
            if (result.IsValid)
                await WriteJson(res, result.Value!);
            else
                await WriteError(res, result.Error!.Message, 404);
        }

        // ✅ POST /api/v1/movies/add
        public async Task Create(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            try
            {
                using var reader = new StreamReader(req.InputStream);
                string body = await reader.ReadToEndAsync();
                var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var movie = JsonSerializer.Deserialize<Movie>(body, opts);

                if (movie == null)
                {
                    await WriteError(res, "Invalid JSON", 400);
                    return;
                }

                Result<Movie> result = await movieService.Create(movie);
                if (result.IsValid)
                    await WriteJson(res, result.Value!, 201);
                else
                    await WriteError(res, result.Error!.Message, 400);
            }
            catch (Exception ex)
            {
                await WriteError(res, ex.Message, 500);
            }
        }

        // ✅ PUT /api/v1/movies/edit?mid=1
        public async Task Update(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            if (!int.TryParse(req.QueryString["mid"], out int id))
            {
                await WriteError(res, "Invalid movie ID", 400);
                return;
            }

            using var reader = new StreamReader(req.InputStream);
            string body = await reader.ReadToEndAsync();
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var movie = JsonSerializer.Deserialize<Movie>(body, opts);

            if (movie == null)
            {
                await WriteError(res, "Invalid JSON", 400);
                return;
            }

            Result<Movie> result = await movieService.Update(id, movie);
            if (result.IsValid)
                await WriteJson(res, result.Value!);
            else
                await WriteError(res, result.Error!.Message, 400);
        }

        // ✅ DELETE /api/v1/movies/remove?mid=1
        public async Task Delete(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            if (!int.TryParse(req.QueryString["mid"], out int id))
            {
                await WriteError(res, "Invalid movie ID", 400);
                return;
            }

            Result<Movie> result = await movieService.Delete(id);
            if (result.IsValid)
                await WriteJson(res, new { message = "Movie deleted successfully" });
            else
                await WriteError(res, result.Error!.Message, 400);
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
            var error = new { error = message };
            await WriteJson(res, error, status);
        }
    }
}
