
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

        public App()
        {
            string host = "http://127.0.0.1:8080/";
            server = new HttpListener();
            server.Prefixes.Add(host);

            Console.WriteLine("Server listening on... " + host);

            var userRepository = new MockUserRepository();
            var userService = new MockUserService(userRepository);
            var userController = new UserController(userService);
            var authController = new AuthController(userService);

            router = new HttpRouter();
            router.Use(HttpUtils.ReadRequestFormData);

            // Routing setup
            router.AddGet("/", authController.LandingPageGet);
            router.AddGet("/users", userController.ViewAllGet);
            router.AddGet("/users/add", userController.AddGet);
            router.AddPost("/users/add", userController.AddPost);
            router.AddGet("/users/view", userController.ViewAGet); // Asegúrate que el método se llama ViewAGet
            router.AddGet("/users/edit", userController.EditGet);
            router.AddPost("/users/edit", userController.EditPost);
            router.AddGet("/users/remove", userController.RemoveGet);
        }

        public async Task Start()
        {
            server.Start();
            while (server.IsListening)
            {
                var ctx = await server.GetContextAsync();
                await HandleContextAsync(ctx);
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

            await router.Handle(req, res, options);
        }
    }
}
