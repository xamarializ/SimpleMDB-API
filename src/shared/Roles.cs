
namespace SimpleMDB.shared
{
    public static class Roles
    {
        public static readonly string ADMIN = "admin";
        public static readonly string USER = "user";
        public static readonly string MODERATOR = "moderator";

        // Keep role names lowercase for consistent comparisons and UI values
        public static List<string> ROLES = new List<string> { "admin", "editor", "user", "viewer" };

        public static bool Check(string role)
        {
            if (string.IsNullOrWhiteSpace(role)) return false;
            return ROLES.Contains(role.ToLower());
        }
    }
}

