using System.Net;
using System.Text.Json;
using System.Collections;
using System.Threading.Tasks;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class ActorApiController
    {
        private readonly IActorService actorService;

        public ActorApiController(IActorService actorService)
        {
            this.actorService = actorService;
        }

        // GET /api/v1/actors?page=1&size=5
        public async Task GetAll(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int page = int.TryParse(req.QueryString["page"], out int p) ? p : 1;
            int size = int.TryParse(req.QueryString["size"], out int s) ? s : 5;

            var result = await actorService.ReadAll(page, size);

            res.ContentType = "application/json";
            if (result.IsValid)
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.OK, JsonSerializer.Serialize(result.Value));
            }
            else
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.BadRequest, JsonSerializer.Serialize(new { error = result.Error!.Message }));
            }
        }

        // GET /api/v1/actors/view?aid=1
        public async Task GetById(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int aid = int.TryParse(req.QueryString["aid"], out int u) ? u : 0;
            var result = await actorService.Read(aid);

            res.ContentType = "application/json";
            if (result.IsValid)
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.OK, JsonSerializer.Serialize(result.Value));
            }
            else
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.NotFound, JsonSerializer.Serialize(new { error = result.Error!.Message }));
            }
        }

        // POST /api/v1/actors/add
        // Body JSON: { "firstname": "John", "lastname": "Doe", "bio": "Actor bio", "rating": 4.8 }
        public async Task Add(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            var body = await HttpUtils.ReadRequestBody(req);
            var newActor = JsonSerializer.Deserialize<Actor>(body ?? "{}");

            if (newActor == null)
            {
                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.BadRequest,
                    JsonSerializer.Serialize(new { error = "Invalid JSON format" }));
                return;
            }

            var result = await actorService.Create(newActor);

            res.ContentType = "application/json";
            if (result.IsValid)
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.Created, JsonSerializer.Serialize(result.Value));
            }
            else
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.BadRequest, JsonSerializer.Serialize(new { error = result.Error!.Message }));
            }
        }

        // PUT /api/v1/actors/edit?aid=1
        // Body JSON: { "firstname": "Updated", "lastname": "Actor", "bio": "Updated bio", "rating": 4.5 }
        public async Task Update(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int aid = int.TryParse(req.QueryString["aid"], out int u) ? u : 0;
            var body = await HttpUtils.ReadRequestBody(req);
            var updatedActor = JsonSerializer.Deserialize<Actor>(body ?? "{}");

            if (updatedActor == null)
            {
                await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.BadRequest,
                    JsonSerializer.Serialize(new { error = "Invalid JSON format" }));
                return;
            }

            var result = await actorService.Update(aid, updatedActor);

            res.ContentType = "application/json";
            if (result.IsValid)
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.OK, JsonSerializer.Serialize(result.Value));
            }
            else
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.BadRequest, JsonSerializer.Serialize(new { error = result.Error!.Message }));
            }
        }

        // DELETE /api/v1/actors/remove?aid=1
        public async Task Delete(HttpListenerRequest req, HttpListenerResponse res, Hashtable options)
        {
            int aid = int.TryParse(req.QueryString["aid"], out int u) ? u : 0;
            var result = await actorService.Delete(aid);

            res.ContentType = "application/json";
            if (result.IsValid)
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.OK, JsonSerializer.Serialize(new { message = "Actor removed successfully" }));
            }
            else
            {
                await HttpUtils.Respond(req, res, options, 
                    (int)HttpStatusCode.NotFound, JsonSerializer.Serialize(new { error = result.Error!.Message }));
            }
        }
    }
}
