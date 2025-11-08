using System.Net;
using System.Text;
using System.Collections;
using System.Collections.Specialized;
using System.Threading.Tasks;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class MovieController
    {
        private readonly IMovieService movieService;

        public MovieController(IMovieService movieService)
        {
            this.movieService = movieService;
        }

        // GET /movies?page=1&size=5
        public async Task ViewMoviesGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int page = int.TryParse(req.QueryString["page"], out int p) ? p : 1;
            int size = int.TryParse(req.QueryString["size"], out int s) ? s : 5;

            Result<PagedResult<Movie>> result = await movieService.ReadAll(page, size);

            if (result.IsValid)
            {
                PagedResult<Movie> pagedResult = result.Value!;
                List<Movie> movies = pagedResult.Values;
                int movieCount = pagedResult.TotalCount;

                string html = MovieHtmlTemplates.ViewAllMoviesGet(movies, movieCount, page, size);
                string content = HtmlTemplates.Base("SimpleMDB", "Movies View All Page", html, message);

                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/");
            }
        }

        // GET /movies/add
        public async Task AddMovieGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string title = req.QueryString["title"] ?? "";
            string year = req.QueryString["year"] ?? "";
            string rating = req.QueryString["rating"] ?? "";
            string description = req.QueryString["description"] ?? "";
            string message = req.QueryString["message"] ?? "";

            string html = MovieHtmlTemplates.AddGetHtml(title, year, rating, description);
            string content = HtmlTemplates.Base("SimpleMDB", "Movies Add Page", html, message);
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
        }

        // POST /movies/add
        public async Task AddMoviePost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            var formData = (NameValueCollection?)options["req.form"] ?? new NameValueCollection();

            string title = formData["title"] ?? "";
            int year = int.TryParse(formData["year"], out int y) ? y : DateTime.Now.Year;
            string description = formData["description"] ?? "";
            float rating = float.TryParse(formData["rating"], out float r) ? r : 5F;

            Movie newMovie = new Movie(0, title, year.ToString(), description, rating);

            Result<Movie> result = await movieService.Create(newMovie);

            if (result.IsValid)
            {
                HttpUtils.AddOptions(options, "redirect", "message", "Movie added successfully!");
                await HttpUtils.Redirect(req, res, options, "/movies");
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/movies/add");
            }
        }

        // GET /movies/view?aid=1
        public async Task ViewMovieGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int aid = int.TryParse(req.QueryString["mid"], out int u) ? u : 1;

            Result<Movie> result = await movieService.Read(aid);

            if (result.IsValid)
            {
                Movie movie = result.Value!;
                string html = MovieHtmlTemplates.ViewMovieGet(movie);
                string content = HtmlTemplates.Base("SimpleMDB", "Movies View Page", html, message);

                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/movies");
            }
        }

        // GET /movies/edit?aid=1
        public async Task EditMovieGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int aid = int.TryParse(req.QueryString["mid"], out int u) ? u : 1;

            Result<Movie> result = await movieService.Read(aid);

            if (result.IsValid)
            {
                Movie movie = result.Value!;
                string html = MovieHtmlTemplates.EditGet(aid, movie);
                string content = HtmlTemplates.Base("SimpleMDB", "Movies Edit Page", html, message);
                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                await HttpUtils.Redirect(req, res, options, "/");
            }
        }

        // POST /movies/edit?aid=1
        public async Task EditMoviePost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int aid = int.TryParse(req.QueryString["mid"], out int u) ? u : 0;
            var formData = (NameValueCollection?)options["req.form"] ?? new NameValueCollection();

            string title = formData["title"] ?? "";
            string year = formData["year"] ?? "";
            string description = formData["description"] ?? "";
            float rating = float.TryParse(formData["rating"], out float r) ? r : 5F;

            Movie movie = new Movie(aid, title, year, description, rating);
            Result<Movie> result = await movieService.Update(aid, movie);

            if (result.IsValid)
            {
                HttpUtils.AddOptions(options, "redirect", "message", "Movie edited successfully");
                await HttpUtils.Redirect(req, res, options, "/movies");
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, $"/movies/edit?mid={aid}");
            }
        }

        // POST /movies/remove?aid=1
        public async Task RemoveMoviePost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int aid = int.TryParse(req.QueryString["mid"], out int u) ? u : -1;

            Result<Movie> result = await movieService.Delete(aid);

            if (result.IsValid)
            {
                HttpUtils.AddOptions(options, "redirect", "message", "Movie removed successfully");
                await HttpUtils.Redirect(req, res, options, "/movies");
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/movies");
            }
        }

        public async Task LandingPageGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string html = HtmlTemplates.Base("SimpleMDB", "Home", "<h1>Bienvenido</h1>", "");
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, html);
        }
    }
}
