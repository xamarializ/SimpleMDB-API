using System.Net;
using System.Text;
using System.Collections;
using System.Collections.Specialized;
using System.Threading.Tasks;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class ActorController
    {
        private readonly IActorService actorService;

        public ActorController(IActorService actorService)
        {
            this.actorService = actorService;
        }

        // GET /actors?page=1&size=5
        public async Task ViewActorsGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            
            int page = int.TryParse(req.QueryString["page"], out int p) ? p : 1;
            int size = int.TryParse(req.QueryString["size"], out int s) ? s : 5;

            Result<PagedResult<Actor>> result = await actorService.ReadAll(page, size);

            if (result.IsValid)
            {
                PagedResult<Actor> pagedResult = result.Value!;
                List<Actor> actors = pagedResult.Values;
                int actorCount = pagedResult.TotalCount;

                string html = ActorHtmlTemplates.ViewAllActorsGet(actors, actorCount, page, size);
                string content = HtmlTemplates.Base("SimpleMDB", "Actors View All Page", html, message);

                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/");
            }
        }

        // GET /actors/add
        public async Task AddActorGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string firstname = req.QueryString["firstname"] ?? "";
            string lastname = req.QueryString["lastname"] ?? "";
            string rating = req.QueryString["rating"] ?? "";
            string bio = req.QueryString["bio"] ?? "";
            string message = req.QueryString["message"] ?? "";

            string html = ActorHtmlTemplates.AddGetHtml(firstname, lastname, rating, bio);
            string content = HtmlTemplates.Base("SimpleMDB", "Actors Add Page", html, message);
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
        }

        // POST /actors/add
        public async Task AddActorPost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            var formData = (NameValueCollection?)options["req.form"] ?? new NameValueCollection();

            string firstname = formData["firstname"] ?? "";
            string lastname = formData["lastname"] ?? "";
            string bio = formData["bio"] ?? "";
            float rating = float.TryParse(formData["rating"], out float r) ? r : 5F;

            Actor newActor = new Actor(0, firstname, lastname, bio, rating);

            Result<Actor> result = await actorService.Create(newActor);

            if (result.IsValid)
            {
                HttpUtils.AddOptions(options, "redirect", "message", "Actor added successfully!");
                await HttpUtils.Redirect(req, res, options, "/actors");
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                HttpUtils.AddOptions(options, "redirect", formData);

                await HttpUtils.Redirect(req, res, options, "/actors/add");
            }
        }

        // GET /actors/view?aid=1
        public async Task ViewActorGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int aid = int.TryParse(req.QueryString["aid"], out int u) ? u : 1;

            Result<Actor> result = await actorService.Read(aid);

            if (result.IsValid)
            {
                Actor actor = result.Value!;
                string html = ActorHtmlTemplates.ViewActorGet(actor);
                string content = HtmlTemplates.Base("SimpleMDB", "Actors View Page", html, message);

                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/actors");
            }
        }

        // GET /actors/edit?aid=1
        public async Task EditActorGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string message = req.QueryString["message"] ?? "";
            int aid = int.TryParse(req.QueryString["aid"], out int u) ? u : 1;

            Result<Actor> result = await actorService.Read(aid);

            if (result.IsValid)
            {
                Actor actor = result.Value!;
                string html = ActorHtmlTemplates.EditGet(aid, actor);
                string content = HtmlTemplates.Base("SimpleMDB", "Actors Edit Page", html, message);
                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, content);
            }
            else
            {
                await HttpUtils.Redirect(req, res, options, "/");
            }
        }

        // POST /actors/edit?aid=1
        public async Task EditActorPost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int aid = int.TryParse(req.QueryString["aid"], out int u) ? u : 0;
            var formData = (NameValueCollection?)options["req.form"] ?? new NameValueCollection();

            string firstname = formData["firstname"] ?? "";
            string lastname = formData["lastname"] ?? "";
            string bio = formData["bio"] ?? "";
            float rating = float.TryParse(formData["rating"], out float r) ? r : 5F;

            Actor actor = new Actor(aid, firstname, lastname, bio, rating);
            Result<Actor> result = await actorService.Update(aid, actor);

            if (result.IsValid)
            {
                HttpUtils.AddOptions(options, "redirect", "message", "Actor edited successfully");
                await HttpUtils.Redirect(req, res, options, "/actors");
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, $"/actors/edit?aid={aid}");
            }
        }

        // POST /actors/remove?aid=1
        public async Task RemoveActorPost(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int aid = int.TryParse(req.QueryString["aid"], out int u) ? u : 1;

            Result<Actor> result = await actorService.Delete(aid);

            if (result.IsValid)
            {
                HttpUtils.AddOptions(options, "redirect", "message", "Actor removed successfully");
                await HttpUtils.Redirect(req, res, options, "/actors");
            }
            else
            {
                HttpUtils.AddOptions(options, "redirect", "message", result.Error!.Message);
                await HttpUtils.Redirect(req, res, options, "/actors");
            }
        }

        public async Task LandingPageGet(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            string html = HtmlTemplates.Base("SimpleMDB", "Home", "<h1>Bienvenido</h1>", "");
            await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.OK, html);
        }
    }
}
