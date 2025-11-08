namespace SimpleMDB
{
public class Program
{
    public static async Task Main(string[] args)
    {
        // Support a migration command: dotnet run --project Simple-MDB.csproj -- migrate-users
        if (args != null && args.Length > 0)
        {
            if (args[0] == "migrate-users")
            {
                // run user migration and exit
                await Users.UserMigration.MigrateUsers();
                return;
            }
            else if (args[0] == "validate-users")
            {
                // run validation (no DB changes) and exit
                await Users.UserMigration.ValidateUsers();
                return;
            }
        }

        var app = new App();
        await app.Start();
    }
}
}
 