
namespace SimpleMDB.shared
{
    public static class Roles
    {
        public static readonly string ADMIN = "admin";
        public static readonly string USER = "user";
        public static readonly string MODERATOR = "moderator";

        public static readonly string[] ROLES = { USER, ADMIN, MODERATOR };

        public static bool Check(string role)
        {
            return ROLES.Contains(role.ToLower());
        }
    }
}
