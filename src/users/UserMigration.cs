using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SimpleMDB.Users
{
    using SimpleMDB.shared;

    public static class UserMigration
    {
        // Migration is not required after salt removal. This method is kept for compatibility but
        // will not mutate the database. Use ValidateUsers to inspect rows and re-seed or fix passwords manually.
        public static async Task MigrateUsers()
        {
            Console.WriteLine("No migration performed: salt has been removed from the schema. If you need to transform stored passwords, do it manually or run a custom script.");
            await Task.CompletedTask;
        }

        // Inspect users' password field and report if passwords look like Base64 or plaintext
        public static async Task ValidateUsers()
        {
            Console.WriteLine("Validating user password fields (no salt schema)...");

            var conn = Environment.GetEnvironmentVariable("SIMPLEMDB_CONN") ?? "Server=127.0.0.1;User ID=root;Password=;";
            var repo = new MySqlUserRepository(conn);

            int page = 1;
            int size = 100;
            int total = 0;
            int looksBase64 = 0;
            var samples = new List<string>();

            while (true)
            {
                var paged = await repo.ReadAll(page, size);
                if (paged == null || paged.Values.Count == 0) break;

                foreach (var user in paged.Values)
                {
                    total++;
                    var pwd = user.Password ?? string.Empty;
                    bool isBase64 = System.Text.RegularExpressions.Regex.IsMatch(pwd, "^[A-Za-z0-9+/=]+$");
                    if (isBase64) looksBase64++;
                    if (samples.Count < 10)
                    {
                        string decoded = "<not-decodable>";
                        try
                        {
                            var b = Convert.FromBase64String(pwd);
                            decoded = System.Text.Encoding.UTF8.GetString(b);
                        }
                        catch { }
                        samples.Add($"id={user.Id}, username={user.Username}, len={pwd.Length}, looks_base64={isBase64}, decoded_sample={decoded}");
                    }
                }

                if (paged.Values.Count < size) break;
                page++;
            }

            Console.WriteLine($"Total users inspected: {total}");
            Console.WriteLine($"Passwords that look like base64: {looksBase64}");
            Console.WriteLine("Sample rows:");
            foreach (var s in samples) Console.WriteLine(s);
        }
    }
}
