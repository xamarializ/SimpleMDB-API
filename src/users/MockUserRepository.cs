using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using SimpleMDB.shared;

namespace SimpleMDB.Repositories
{
    public class MockUserRepository : IUserRepository
    {
        private List<User> users;
        private int idCount;

        public MockUserRepository()
        {
            users = new List<User>();
            idCount = 0;

            var usernames = new string[]
            {
                "papo", "pepe", "popo", "pipo",
                "momo", "moma", "mama", "papa",
                "lalo", "lola", "lala", "lilo"
            };

            Random r = new Random();

            foreach (var username in usernames)
            {
                // deterministic password so we can know admin credentials during testing
                var passPlain = $"TempPass#{idCount}";
                var role = Roles.ROLES[r.Next(Roles.ROLES.Count)];

                // store encoded password so GetToken will match (service compares stored == Encode(input))
                var passEncoded = MockUserService.Encode(passPlain);

                User user = new User
                {
                    Id = idCount,
                    Username = username,
                    Password = passEncoded,
                    Role = role
                };

                // keep plaintext locally for logging/visibility
                user.Password = passEncoded;

                idCount++;
                users.Add(user);
            }

            // Log seeded users for visibility during development
            Console.WriteLine("Seeded mock users (id, username, role, plaintext password shown for testing):");
            int idx = 0;
            foreach (var u in users)
            {
                var plain = $"TempPass#{idx}";
                Console.WriteLine($"  Id={u.Id}, Username={u.Username}, Role={u.Role}, Password={plain}");
                idx++;
            }
        }

        public async Task<PagedResult<User>> ReadAll(int page, int size)
        {
            int totalCount = users.Count;
            int start = Math.Clamp((page - 1) * size, 0, totalCount);
            int length = Math.Clamp(size, 0, totalCount - start);
            List<User> values = users.Skip(start).Take(length).ToList();
            var pagedResult = new PagedResult<User>(values, totalCount);
            return await Task.FromResult(pagedResult);
        }

        public async Task<User?> Create(User user)
        {
            user.Id = idCount++;
            users.Add(user);
            return await Task.FromResult(user);
        }

        public async Task<User?> Read(int id)
        {
            User? user = users.FirstOrDefault(u => u.Id == id);
            return await Task.FromResult(user);
        }

        public async Task<User?> Update(int id, User newUser)
        {
            User? user = users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.Username = newUser.Username;
                user.Password = newUser.Password;
                user.Role = newUser.Role;
            }
            return await Task.FromResult(user);
        }

        public async Task<User?> Delete(int id)
        {
            User? user = users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                users.Remove(user);
            }
            return await Task.FromResult(user);
        }

        public async Task<User?> GetUserByUsername(string username)
        {
            User? user = users.FirstOrDefault(u => u.Username == username);
            return await Task.FromResult(user);
        }
    }
}
