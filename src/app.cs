using System.Net;
using System.Text;
using System.Collections;
using System.Threading.Tasks;
using SimpleMDB.shared;
using SimpleMDB.Repositories;

namespace SimpleMDB
{
    public class App
    {
        private HttpListener server;
        private HttpRouter router;
        private int requestId;

        public App()
        {
            string host = Environment.GetEnvironmentVariable("SIMPLE_MDB_HOST") ?? "http://localhost:8080/";
            server = new HttpListener();
            server.Prefixes.Add(host);
            requestId = 0;

            Console.WriteLine("Server listening on... " + host);

            var userRepository = new MockUserRepository();
            var userService = new MockUserService(userRepository);
            var userController = new UserController(userService);
            var userAuthController = new AuthController(userService);

            // var actorRepository = new MockActorRepository();
            var actorRepository = new MySqlActorRepository("Server=localhost;Database=simplemdb;User ID=simplemdb;Password=tu_password;SslMode=None;");
            var actorService = new MockActorService(actorRepository);
            var actorController = new ActorController(actorService);

            // var movieRepository = new MockMovieRepository();
            var movieRepository = new MySqlMovieRepository("Server=localhost;Database=simplemdb;User ID=root;Password=tu_password;SslMode=None;");
            var movieService = new MockMovieService(movieRepository);
            var movieController = new MovieController(movieService);

            var actorMovieRepository = new MockActorMovieRepository(actorRepository, movieRepository);
            var actorMovieService = new MockActorMovieService(actorMovieRepository);
            var actorMovieController = new ActorMovieController(actorMovieService, actorService, movieService);

            // Var API Controllers
            var usersApiController = new UsersApiController(userService);
            var moviesApiController = new MoviesApiController(movieService);
            var actorsApiController = new ActorApiController(actorService);
            var actorMoviesApiController = new ActorMoviesApiController(actorMovieService);
            var authApiController = new AuthApiController(userService);


            router = new HttpRouter();
            router.Use(HttpUtils.ServeStaticFile);
            router.Use(HttpUtils.ReadRequestFormData);

            router.AddGet("/", userAuthController.LandingPageGet);
            router.AddGet("/register", userAuthController.RegisterGet);
            router.AddPost("/register", userAuthController.RegisterPost);
            router.AddGet("/login", userAuthController.LoginrGet);
            router.AddPost("/login", userAuthController.LoginPost);
            router.AddPost("/logout", userAuthController.LogoutPost);


            router.AddGet("/users", userAuthController.CheckAdmin, userController.ViewUsersGet);
            router.AddGet("/users/add", userAuthController.CheckAdmin, userController.AddUserGet);
            router.AddPost("/users/add", userAuthController.CheckAdmin, userController.AddUserPost);
            router.AddGet("/users/view", userAuthController.CheckAdmin, userController.ViewUserGet); 
            router.AddGet("/users/edit", userAuthController.CheckAdmin, userController.EditUserGet);
            router.AddPost("/users/edit", userAuthController.CheckAdmin, userController.EditUserPost);
            router.AddPost("/users/remove", userAuthController.CheckAdmin, userController.RemoveUserPost);
            

            router.AddGet("/actors", actorController.ViewActorsGet);
            router.AddGet("/actors/add", userAuthController.CheckAuth, actorController.AddActorGet);
            router.AddPost("/actors/add", userAuthController.CheckAuth, actorController.AddActorPost);
            router.AddGet("/actors/view", userAuthController.CheckAuth, actorController.ViewActorGet);
            router.AddGet("/actors/edit", userAuthController.CheckAuth, actorController.EditActorGet);
            router.AddPost("/actors/edit", userAuthController.CheckAuth, actorController.EditActorPost);
            router.AddPost("/actors/remove", userAuthController.CheckAuth, actorController.RemoveActorPost);

            router.AddGet("/movies", movieController.ViewMoviesGet);
            router.AddGet("/movies/add",userAuthController.CheckAuth, movieController.AddMovieGet);
            router.AddPost("/movies/add",userAuthController.CheckAuth, movieController.AddMoviePost);
            router.AddGet("/movies/view",userAuthController.CheckAuth, movieController.ViewMovieGet);
            router.AddGet("/movies/edit",userAuthController.CheckAuth, movieController.EditMovieGet);
            router.AddPost("/movies/edit",userAuthController.CheckAuth, movieController.EditMoviePost);
            router.AddPost("/movies/remove",userAuthController.CheckAuth, movieController.RemoveMoviePost);

            router.AddGet("/actors/movies",userAuthController.CheckAuth, actorMovieController.ViewAllMoviesByActor);
            router.AddGet("/actors/movies/add",userAuthController.CheckAuth, actorMovieController.AddMoviesByActorGet);
            router.AddPost("/actors/movies/add",userAuthController.CheckAuth, actorMovieController.AddMoviesByActorPost);
            router.AddPost("/actors/movies/remove",userAuthController.CheckAuth, actorMovieController.RemoveMoviesByActorPost);
            
            router.AddGet("/movies/actors",userAuthController.CheckAuth, actorMovieController.ViewAllActorsByMovie);
            router.AddGet("/movies/actors/add",userAuthController.CheckAuth, actorMovieController.AddActorsByMovieGet);
            router.AddPost("/movies/actors/add",userAuthController.CheckAuth, actorMovieController.AddActorByMoviePost);
            router.AddPost("/movies/actors/remove",userAuthController.CheckAuth, actorMovieController.RemoveActorsByMoviePost);        

            // =======================================================
            // === NUEVAS RUTAS API JSON ===
            // =======================================================

            router.Map("GET", "/api/v1/actors", actorsApiController.GetAll);
            router.Map("GET", "/api/v1/actors/view", actorsApiController.GetById);
            router.Map("POST", "/api/v1/actors/add", actorsApiController.Add);
            router.Map("PUT", "/api/v1/actors/edit", actorsApiController.Update);
            router.Map("DELETE", "/api/v1/actors/remove", actorsApiController.Delete);

            router.Map("GET", "/api/v1/movies", moviesApiController.GetAll);
            router.Map("GET", "/api/v1/movies/view", moviesApiController.GetById);
            router.Map("POST", "/api/v1/movies/add", moviesApiController.Create);
            router.Map("PUT", "/api/v1/movies/edit", moviesApiController.Update);
            router.Map("DELETE", "/api/v1/movies/remove", moviesApiController.Delete);

            router.Map("POST", "/api/v1/auth/register", authApiController.Register);
            router.Map("POST", "/api/v1/auth/login", authApiController.Login);
            router.Map("POST", "/api/v1/auth/logout", authApiController.Logout);
            router.Map("GET", "/api/v1/auth/check", authApiController.CheckAuth);
            router.Map("GET", "/api/v1/auth/check-admin", authApiController.CheckAdmin);

            router.Map("GET", "/api/v1/users", usersApiController.GetAll);
            router.Map("GET", "/api/v1/users/view", usersApiController.GetById);
            router.Map("POST", "/api/v1/users/add", usersApiController.Create);
            router.Map("PUT", "/api/v1/users/edit", usersApiController.Update);
            router.Map("DELETE", "/api/v1/users/remove", usersApiController.Delete);

            router.Map("GET", "/api/v1/actors-movies", actorMoviesApiController.GetMoviesByActor);
            router.Map("GET", "/api/v1/actors-movies/by-movie", actorMoviesApiController.GetActorsByMovie);
            router.Map("POST", "/api/v1/actors-movies/add", actorMoviesApiController.Create);
            router.Map("DELETE", "/api/v1/actors-movies/remove", actorMoviesApiController.Delete);
            
    // Duplicate/incorrect AddRoute registrations removed:
    // - `AddRoute` is not a method on HttpRouter (use Map/AddGet/AddPost/etc.)
    // - Constructing `UsersApiController()` without the required IUserService
    //   parameter would cause CS7036. Routes for the users API are already
    //   registered above via `router.Map("...", usersApiController.Method)`.
            
            
            
            }
        public async Task Start()
        {
            try
            {
                Console.WriteLine("Binding HttpListener to prefixes:");
                foreach (var p in server.Prefixes) Console.WriteLine("  " + p);
                server.Start();
                Console.WriteLine($"HttpListener started: IsListening={server.IsListening}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to start HttpListener: " + ex);

                try
                {
                    var user = Environment.UserName;
                    Console.WriteLine();
                    Console.WriteLine("Common cause: missing URL reservation (URL ACL) for HttpListener on Windows.");
                    Console.WriteLine("To fix, run an elevated (Administrator) command prompt and execute the following:");
                    Console.WriteLine($"    netsh http add urlacl url=http://localhost:8080/ user=%USERNAME%  # or use user={user}");
                    Console.WriteLine();
                    Console.WriteLine("Or run the server as Administrator to bypass URL ACL requirements (for testing):");
                    Console.WriteLine("    Right-click CMD -> Run as administrator -> dotnet run");
                    Console.WriteLine();
                }
                catch { }

                throw;
            }

            try
            {
                while (server.IsListening)
                {
                    var ctx = await server.GetContextAsync();
                    _ = HandleContextAsync(ctx);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in Start loop: " + ex);
                throw;
            }
        }

        public void Stop()
        {
            server.Stop();
            server.Close();
        }

        private async Task HandleContextAsync(HttpListenerContext ctx)
        {
            var req = ctx.Request;
            var res = ctx.Response;
            var options = new Hashtable();

            var rid = req.Headers["X-Request-ID"] as string ?? requestId.ToString().PadLeft(6, '0');
            var method = req.HttpMethod;
            var rawUrl = req.RawUrl;
            var remoteEndPoint = req.RemoteEndPoint;
            res.StatusCode = HttpRouter.RESPONSE_NOT_SENT_YET;
            DateTime startTime = DateTime.UtcNow;
            requestId++;

            string error = "";

            try
            {
                await router.Handle(req, res, options);
            }
            catch (Exception ex)
            {
                error = ex.ToString();

                if (res.StatusCode == HttpRouter.RESPONSE_NOT_SENT_YET)
                {
                    if (Environment.GetEnvironmentVariable("DEVELOPMENT_MODE") != "Production")
                    {
                        string html = HtmlTemplates.Base("SimpleMDB", "Error Page", ex.ToString(), ex.Message);
                        await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.InternalServerError, html);
                    }
                    else
                    {
                        string html = HtmlTemplates.Base("SimpleMDB", "Error Page", "An error occurred", "");
                        await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.InternalServerError, html);
                    }
                }
            }
            finally
            {
                if (res.StatusCode == HttpRouter.RESPONSE_NOT_SENT_YET)
                {
                    string html = HtmlTemplates.Base("SimpleMDB", "Not Found Page", "Resource not found", "");
                    await HttpUtils.Respond(req, res, options, (int)HttpStatusCode.NotFound, html);
                }
            }

            TimeSpan elapsedTime = DateTime.UtcNow - startTime;
            Console.WriteLine($"Request {rid}: {method} {rawUrl} from {remoteEndPoint} --> {res.StatusCode} ({res.ContentLength64} bytes) in {elapsedTime.TotalMilliseconds} ms");
        }
    }
}
