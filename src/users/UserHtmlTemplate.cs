using System.Text;

namespace SimpleMDB.shared
{
    public class UserHtmlTemplates
    {
        private static string Escape(string? s) => string.IsNullOrEmpty(s) ? string.Empty : System.Net.WebUtility.HtmlEncode(s);

        public static string ViewAllUsersGet(List<User> users, int userCount, int page, int size)
        {
            int pageCount = (int)Math.Ceiling((double)userCount / size);
                // enable flags: true when the link should be active
                string pEnable = (page > 1).ToString().ToLower();
                string nEnable = (page < pageCount).ToString().ToLower();

            var sb = new StringBuilder();
            sb.AppendLine("<div class=\"add\">\n    <a href=\"/users/add\">Add New User</a>\n</div>");
            sb.AppendLine("<table class=\"viewall\">\n<thead>\n<th>ID</th>\n<th>Username</th>\n<th>Password</th>\n<th>Role</th>\n<th>Rating</th>\n<th>View</th>\n<th>Edit</th>\n<th>Remove</th>\n</thead>\n<tbody>");

            foreach (var user in users)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{user.Id}</td>");
                sb.AppendLine($"<td>{Escape(user.Username)}</td>");
                sb.AppendLine($"<td>{Escape(user.Password)}</td>");
                sb.AppendLine($"<td>{Escape(user.Role)}</td>");
                sb.AppendLine($"<td>{user.Rating:F1}</td>");
                sb.AppendLine($"<td><a href=\"/users/view?uid={user.Id}\">View</a></td>");
                sb.AppendLine($"<td><a href=\"/users/edit?uid={user.Id}\">Edit</a></td>");
                sb.AppendLine($"<td>\n<form action=\"/users/remove?uid={user.Id}\" method=\"POST\" onsubmit=\"return confirm('Are you sure you want to delete this user?')\">\n<input type=\"submit\" value=\"Remove\">\n</form>\n</td>");
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody>\n</table>");

            sb.AppendLine("<div class=\"pagination\">\n" +
                              $"<a href=\"?page=1&size={size}\" onclick=\"return {pEnable};\">First</a>\n" +
                              $"<a href=\"?page={page - 1}&size={size}\" onclick=\"return {pEnable};\">Prev</a>\n" +
                              $"<span>{page} / {pageCount}</span>\n" +
                              $"<a href=\"?page={page + 1}&size={size}\" onclick=\"return {nEnable};\">Next</a>\n" +
                              $"<a href=\"?page={pageCount}&size={size}\" onclick=\"return {nEnable};\">Last</a>\n</div>");

            return sb.ToString();
        }

        public static string AddUserGet(string username, string role)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<form class=\"addform\" action=\"/users/add\" method=\"POST\">");
            sb.AppendLine("<label for=\"username\">Username</label>");
            sb.AppendLine($"<input id=\"username\" name=\"username\" type=\"text\" placeholder=\"Username\" value=\"{Escape(username)}\">");
            sb.AppendLine("<label for=\"password\">Password</label>");
            sb.AppendLine("<input id=\"password\" name=\"password\" type=\"password\" placeholder=\"Password\">");
            sb.AppendLine("<label for=\"role\">Role</label>");
            sb.AppendLine("<select id=\"role\" name=\"role\">");

            foreach (var r in Roles.ROLES)
            {
                string selected = r == role ? " selected" : string.Empty;
                sb.AppendLine($"<option value=\"{Escape(r)}\"{selected}>{Escape(r)}</option>");
            }

            sb.AppendLine("</select>");
            sb.AppendLine("<label for=\"rating\">Rating</label>");
            sb.AppendLine("<input id=\"rating\" name=\"rating\" type=\"number\" step=\"0.1\" min=\"0\" max=\"5\" placeholder=\"Rating\">");
            sb.AppendLine("<input type=\"submit\" value=\"Add\">\n</form>");
            return sb.ToString();
        }

        public static string ViewUserGet(User user)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<table class=\"view\">\n<thead>\n<th>Id</th>\n<th>Username</th>\n<th>Password</th>\n<th>Role</th>\n<th>Rating</th>\n</thead>\n<tbody>");
            sb.AppendLine("<tr>");
            sb.AppendLine($"<td>{user.Id}</td>");
            sb.AppendLine($"<td>{Escape(user.Username)}</td>");
            sb.AppendLine($"<td>{Escape(user.Password)}</td>");
            sb.AppendLine($"<td>{Escape(user.Role)}</td>");
            sb.AppendLine($"<td>{user.Rating:F1}</td>");
            sb.AppendLine("</tr>");
            sb.AppendLine("</tbody>\n</table>");
            return sb.ToString();
        }

        public static string EditGet(int uid, User user)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"<form class=\"editform\" action=\"/users/edit?uid={uid}\" method=\"POST\">");
            sb.AppendLine("<label for=\"username\">Username</label>");
            sb.AppendLine($"<input id=\"username\" name=\"username\" type=\"text\" placeholder=\"Username\" value=\"{Escape(user.Username)}\">");
            sb.AppendLine("<label for=\"password\">Password</label>");
            sb.AppendLine($"<input id=\"password\" name=\"password\" type=\"password\" placeholder=\"Password\" value=\"{Escape(user.Password)}\">");
            sb.AppendLine("<label for=\"role\">Role</label>");
            sb.AppendLine("<select id=\"role\" name=\"role\">");

            foreach (var role in Roles.ROLES)
            {
                string selected = role == user.Role ? " selected" : string.Empty;
                sb.AppendLine($"<option value=\"{Escape(role)}\"{selected}>{Escape(role)}</option>");
            }

            sb.AppendLine("</select>");
            sb.AppendLine("<label for=\"rating\">Rating</label>");
            sb.AppendLine($"<input id=\"rating\" name=\"rating\" type=\"number\" step=\"0.1\" min=\"0\" max=\"5\" value=\"{user.Rating:F1}\">");
            sb.AppendLine("<input type=\"submit\" value=\"Edit\">\n</form>");
            return sb.ToString();
        }
    }
}
