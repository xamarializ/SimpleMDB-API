using System;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Specialized;
using System.Web;
using SimpleMDB.shared;

namespace SimpleMDB
{
    public class MockUserService : IUserService
    {
        private readonly IUserRepository userRepository;

        public MockUserService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
            // Ensure initial admin user exists synchronously during startup
            try
            {
                // create a default admin with a known password for testing
                var admin = new User(0, "admin", "admin123", Roles.ADMIN);
                // store encoded password without salt
                admin.Password = Encode(admin.Password);
                userRepository.Create(admin).GetAwaiter().GetResult();
            }
            catch
            {
                // ignore any errors creating initial admin during startup
            }
        }

        public async Task<Result<PagedResult<User>>> ReadAll(int page, int size)
        {
            var pagedResult = await userRepository.ReadAll(page, size);

            return pagedResult == null
                ? new Result<PagedResult<User>>(new Exception("No results found"))
                : new Result<PagedResult<User>>(pagedResult);
        }

        public async Task<Result<User>> Create(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Role))
                user.Role = Roles.USER;

            if (string.IsNullOrWhiteSpace(user.Username))
                return new Result<User>(new Exception("Username cannot be empty."));
            if (user.Username.Length > 16)
                return new Result<User>(new Exception("Username cannot have more than 16 characters."));
            if (await userRepository.GetUserByUsername(user.Username) != null)
                return new Result<User>(new Exception("Username already taken."));

            if (string.IsNullOrWhiteSpace(user.Password))
                return new Result<User>(new Exception("Password cannot be empty."));
            if (user.Password.Length < 16)
                return new Result<User>(new Exception("Password cannot have less than 16 characters."));

            if (!Roles.Check(user.Role))
                return new Result<User>(new Exception("Role is not valid."));

            // store encoded password without salt
            user.Password = Encode(user.Password);

            User? createdUser = await userRepository.Create(user);

            return createdUser == null
                ? new Result<User>(new Exception("User could not be created"))
                : new Result<User>(createdUser);
        }

        public async Task<Result<User>> Read(int id)
        {
            User? user = await userRepository.Read(id);

            return user == null
                ? new Result<User>(new Exception("User could not be read"))
                : new Result<User>(user);
        }

        public async Task<Result<User>> Update(int id, User newUser)
        {
            if (string.IsNullOrWhiteSpace(newUser.Role))
                newUser.Role = Roles.USER;

            if (string.IsNullOrWhiteSpace(newUser.Username))
                return new Result<User>(new Exception("Username cannot be empty."));
            if (newUser.Username.Length > 16)
                return new Result<User>(new Exception("Username cannot have more than 16 characters."));
            var existingUser = await userRepository.GetUserByUsername(newUser.Username);
            if (existingUser != null && existingUser.Id != id)
                return new Result<User>(new Exception("Username already taken."));

            if (string.IsNullOrWhiteSpace(newUser.Password))
                return new Result<User>(new Exception("Password cannot be empty."));
            if (newUser.Password.Length > 16)
                return new Result<User>(new Exception("Password cannot have more than 16 characters."));

            if (!Roles.Check(newUser.Role))
                return new Result<User>(new Exception("Role is not valid."));

            // store encoded password without salt
            newUser.Password = Encode(newUser.Password);

            User? updatedUser = await userRepository.Update(id, newUser);

            return updatedUser == null
                ? new Result<User>(new Exception("User could not be updated"))
                : new Result<User>(updatedUser);
        }

        public async Task<Result<User>> Delete(int id)
        {
            User? user = await userRepository.Delete(id);

            return user == null
                ? new Result<User>(new Exception("User could not be deleted"))
                : new Result<User>(user);
        }

        public async Task<Result<string>> GetToken(string username, string password)
        {
            User? user = await userRepository.GetUserByUsername(username);

            if (user != null && string.Equals(user.Password, Encode(password)))
            {
                string token = Encode($"username={user.Username}&role={user.Role}&expires={DateTime.Now.AddMinutes(60)}");
                return new Result<string>(token);
            }
            else
            {
                return new Result<string>(new Exception("Invalid username or password"));
            }
        }

        public Task<Result<NameValueCollection>> ValidateToken(string token)
        {
            if (!string.IsNullOrWhiteSpace(token))
            {
                NameValueCollection? claims = HttpUtility.ParseQueryString(Decode(token));
                return Task.FromResult(new Result<NameValueCollection>(claims));
            }
            else
            {
                return Task.FromResult(new Result<NameValueCollection>(new Exception("Invalid token")));
            }
        }

        public static string Encode(string plaintext)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(plaintext));
        }

        public static string Decode(string cyphertext)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(cyphertext));
        }
    }
}
