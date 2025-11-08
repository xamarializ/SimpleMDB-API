using SimpleMDB.shared;

namespace SimpleMDB
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = Roles.USER; // use string to match Roles
        public float Rating { get; set; } = 0.0f; // added Rating used by templates

    // parameterless constructor for object initializers
        public User() { }

        public User(int id, string username, string password, string role, float rating = 0.0f)
        {
            Id = id;
            Username = username;
            Password = password;
            Role = role;
            Rating = rating;
        }
    }
}
