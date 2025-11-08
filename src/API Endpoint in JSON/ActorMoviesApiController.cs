using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using SimpleMDB.shared;
using System.Collections;

namespace SimpleMDB
{
    public class ActorMoviesApiController
    {
        private readonly IActorMovieService actorMovieService;

        public ActorMoviesApiController(IActorMovieService actorMovieService)
        {
            this.actorMovieService = actorMovieService;
        }

        // ✅ GET /api/v1/actors-movies?aid=1&page=1&size=5
        public async Task GetMoviesByActor(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            if (!int.TryParse(req.QueryString["aid"], out int aid))
            {
                await WriteError(res, "Invalid actor ID", 400);
                return;
            }

            int page = int.TryParse(req.QueryString["page"], out int p) ? p : 1;
            int size = int.TryParse(req.QueryString["size"], out int s) ? s : 5;

            var result = await actorMovieService.ReadAllMoviesByActor(aid, page, size);

            if (result.IsValid)
                await WriteJson(res, result.Value!);
            else
                await WriteError(res, result.Error?.Message ?? "Failed to fetch movies by actor", 404);
        }

        // ✅ GET /api/v1/actors-movies/by-movie?mid=1&page=1&size=5
        public async Task GetActorsByMovie(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            if (!int.TryParse(req.QueryString["mid"], out int mid))
            {
                await WriteError(res, "Invalid movie ID", 400);
                return;
            }

            int page = int.TryParse(req.QueryString["page"], out int p) ? p : 1;
            int size = int.TryParse(req.QueryString["size"], out int s) ? s : 5;

            var result = await actorMovieService.ReadAllActorsByMovie(mid, page, size);

            if (result.IsValid)
                await WriteJson(res, result.Value!);
            else
                await WriteError(res, result.Error?.Message ?? "Failed to fetch actors by movie", 404);
        }

        // ✅ POST /api/v1/actors-movies/add
        public async Task Create(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            try
            {
                using var reader = new StreamReader(req.InputStream);
                string body = await reader.ReadToEndAsync();
                var dto = JsonSerializer.Deserialize<ActorMovieDto>(body);

                if (dto == null)
                {
                    await WriteError(res, "Invalid JSON", 400);
                    return;
                }

                var result = await actorMovieService.Create(dto.ActorId, dto.MovieId, dto.RoleName);

                if (result.IsValid)
                    await WriteJson(res, result.Value!, 201);
                else
                    await WriteError(res, result.Error?.Message ?? "Failed to create actor-movie relation", 400);
            }
            catch (Exception ex)
            {
                await WriteError(res, ex.Message, 500);
            }
        }

        // ✅ DELETE /api/v1/actors-movies/remove?amid=1
        public async Task Delete(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            if (!int.TryParse(req.QueryString["amid"], out int amid))
            {
                await WriteError(res, "Invalid ActorMovie ID", 400);
                return;
            }

            var result = await actorMovieService.Delete(amid);

            if (result.IsValid)
                await WriteJson(res, new { message = "ActorMovie deleted successfully" });
            else
                await WriteError(res, result.Error?.Message ?? "Failed to delete ActorMovie", 400);
        }

        // DTO para POST
        public class ActorMovieDto
        {
            public int ActorId { get; set; }
            public int MovieId { get; set; }
            public string RoleName { get; set; } = "";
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
