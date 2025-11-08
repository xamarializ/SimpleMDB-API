using System;
using System.Collections.Generic;
using System.Text;
using SimpleMDB.shared;

namespace SimpleMDB
{
        public static class ActorMovieHtmlTemplates
        {
                public static string ViewAllMoviesByActor(Actor actor, List<(ActorMovie, Movie)> amms, int totalCount, int page, int size)
                {
                        int pageCount = Math.Max(1, (int)Math.Ceiling((double)totalCount / Math.Max(1, size)));
                        var rows = new StringBuilder();

                        foreach (var (am, movie) in amms)
                        {
                                rows.AppendLine("<tr>")
                                        .AppendLine($"  <td>{movie.Id}</td>")
                                        .AppendLine($"  <td>{Escape(movie.Title)}</td>")
                                        .AppendLine($"  <td>{movie.Year}</td>")
                                        .AppendLine($"  <td>{Escape(movie.Description)}</td>")
                                        .AppendLine($"  <td>{movie.Rating}</td>")
                                        .AppendLine($"  <td>{Escape(am.RoleName)}</td>")
                                        .AppendLine($"  <td><form action='/actors/movies/remove?amid={am.Id}' method='POST'><input type='submit' value='Remove'></form></td>")
                                        .AppendLine("</tr>");
                        }

                        var sb = new StringBuilder();
                        sb.AppendLine("<div class='add' style='margin-bottom:10px;'>");
                        sb.AppendLine($"  <a href='/actors/movies/add?aid={actor.Id}' style='display:inline-block;padding:4px 8px;background:#eef;border:1px solid #99c;border-radius:4px;'>Add New ActorMovie</a>");
                        sb.AppendLine("</div>");

                        sb.AppendLine("<table class='viewall'>");
                        sb.AppendLine("  <thead>");
                        sb.AppendLine("    <th>ID</th>");
                        sb.AppendLine("    <th>Title</th>");
                        sb.AppendLine("    <th>Year</th>");
                        sb.AppendLine("    <th>Description</th>");
                        sb.AppendLine("    <th>Rating</th>");
                        sb.AppendLine("    <th>Role Name</th>");
                        sb.AppendLine("    <th>Remove</th>");
                        sb.AppendLine("  </thead>");
                        sb.AppendLine("  <tbody>");
                        sb.AppendLine(rows.ToString());
                        sb.AppendLine("  </tbody>");
                        sb.AppendLine("</table>");

                        int prevPage = Math.Max(1, page - 1);
                        int nextPage = Math.Min(pageCount, page + 1);
                        sb.AppendLine("<div class='pagination'>");
                        sb.AppendLine($"  <a href='?aid={actor.Id}&page=1&size={size}' class='first' {(page<=1 ? "disabled" : "")}>First</a>");
                        sb.AppendLine($"  <a href='?aid={actor.Id}&page={prevPage}&size={size}' class='prev' {(page<=1 ? "disabled" : "")}>Prev</a>");
                        sb.AppendLine($"  <span>{page} / {pageCount}</span>");
                        sb.AppendLine($"  <a href='?aid={actor.Id}&page={nextPage}&size={size}' class='next' {(page>=pageCount ? "disabled" : "")}>Next</a>");
                        sb.AppendLine($"  <a href='?aid={actor.Id}&page={pageCount}&size={size}' class='last' {(page>=pageCount ? "disabled" : "")}>Last</a>");
                        sb.AppendLine("</div>");

                        return sb.ToString();
                }

                public static string ViewAllActorsByMovie(Movie movie, List<(ActorMovie, Actor)> amas, int totalCount, int page, int size)
                {
                        int pageCount = Math.Max(1, (int)Math.Ceiling((double)totalCount / Math.Max(1, size)));
                        var rows = new StringBuilder();

                        foreach (var (am, actor) in amas)
                        {
                                rows.AppendLine("<tr>")
                                        .AppendLine($"  <td>{actor.Id}</td>")
                                        .AppendLine($"  <td>{Escape(actor.Firstname)}</td>")
                                        .AppendLine($"  <td>{Escape(actor.Lastname)}</td>")
                                        .AppendLine($"  <td>{Escape(actor.Bio)}</td>")
                                        .AppendLine($"  <td>{actor.Rating}</td>")
                                        .AppendLine($"  <td>{Escape(am.RoleName)}</td>")
                                        .AppendLine($"  <td><form action='/movies/actors/remove?amid={am.Id}' method='POST'><input type='submit' value='Remove'></form></td>")
                                        .AppendLine("</tr>");
                        }

                        var sb = new StringBuilder();
                        sb.AppendLine("<div class='add' style='margin-bottom:10px;'>");
                        sb.AppendLine($"  <a href='/movies/actors/add?mid={movie.Id}' style='display:inline-block;padding:4px 8px;background:#eef;border:1px solid #99c;border-radius:4px;'>Add New ActorMovie</a>");
                        sb.AppendLine("</div>");

                        sb.AppendLine("<table class='viewall'>");
                        sb.AppendLine("  <thead>");
                        sb.AppendLine("    <th>ID</th>");
                        sb.AppendLine("    <th>First Name</th>");
                        sb.AppendLine("    <th>Last Name</th>");
                        sb.AppendLine("    <th>Bio</th>");
                        sb.AppendLine("    <th>Rating</th>");
                        sb.AppendLine("    <th>Role Name</th>");
                        sb.AppendLine("    <th>Remove</th>");
                        sb.AppendLine("  </thead>");
                        sb.AppendLine("  <tbody>");
                        sb.AppendLine(rows.ToString());
                        sb.AppendLine("  </tbody>");
                        sb.AppendLine("</table>");

                        int prevPage = Math.Max(1, page - 1);
                        int nextPage = Math.Min(pageCount, page + 1);
                        sb.AppendLine("<div class='pagination'>");
                        sb.AppendLine($"  <a href='?mid={movie.Id}&page=1&size={size}' class='first' {(page<=1 ? "disabled" : "")}>First</a>");
                        sb.AppendLine($"  <a href='?mid={movie.Id}&page={prevPage}&size={size}' class='prev' {(page<=1 ? "disabled" : "")}>Prev</a>");
                        sb.AppendLine($"  <span>{page} / {pageCount}</span>");
                        sb.AppendLine($"  <a href='?mid={movie.Id}&page={nextPage}&size={size}' class='next' {(page>=pageCount ? "disabled" : "")}>Next</a>");
                        sb.AppendLine($"  <a href='?mid={movie.Id}&page={pageCount}&size={size}' class='last' {(page>=pageCount ? "disabled" : "")}>Last</a>");
                        sb.AppendLine("</div>");

                        return sb.ToString();
                }

                public static string AddMoviesByActor(Actor actor, List<Movie> movies)
                {
                        var options = new StringBuilder();
                        foreach (var movie in movies)
                        {
                                options.AppendLine($"<option value=\"{movie.Id}\">{Escape(movie.Title)} ({movie.Year})</option>");
                        }

                        var sb = new StringBuilder();
                        sb.AppendLine("<form action='/actors/movies/add' method='POST'>");
                        sb.AppendLine("  <label for='aid'>Actor</label>");
                        sb.AppendLine("  <select id='aid' name='aid'>");
                        sb.AppendLine($"    <option value='{actor.Id}'>{Escape(actor.Firstname)} {Escape(actor.Lastname)}</option>");
                        sb.AppendLine("  </select>");
                        sb.AppendLine("  <label for='mid'>Movies</label>");
                        sb.AppendLine("  <select id='mid' name='mid'>");
                        sb.AppendLine(options.ToString());
                        sb.AppendLine("  </select>");
                        sb.AppendLine("  <label for='rolename'>Role Name</label>");
                        sb.AppendLine("  <input id='rolename' name='rolename' type='text' placeholder='Role Name'>");
                        sb.AppendLine("  <input type='submit' value='Add'>");
                        sb.AppendLine("</form>");

                        return sb.ToString();
                }

                public static string AddActorsByMovie(Movie movie, List<Actor> actors)
                {
                        var options = new StringBuilder();
                        foreach (var actor in actors)
                        {
                                options.AppendLine($"<option value=\"{actor.Id}\">{Escape(actor.Firstname)} {Escape(actor.Lastname)}</option>");
                        }

                        var sb = new StringBuilder();
                        sb.AppendLine("<form action='/movies/actors/add' method='POST'>");
                        sb.AppendLine("  <label for='mid'>Movie</label>");
                        sb.AppendLine("  <select id='mid' name='mid'>");
                        sb.AppendLine($"    <option value='{movie.Id}'>{Escape(movie.Title)} ({movie.Year})</option>");
                        sb.AppendLine("  </select>");
                        sb.AppendLine("  <label for='aid'>Actors</label>");
                        sb.AppendLine("  <select id='aid' name='aid'>");
                        sb.AppendLine(options.ToString());
                        sb.AppendLine("  </select>");
                        sb.AppendLine("  <label for='rolename'>Role Name</label>");
                        sb.AppendLine("  <input id='rolename' name='rolename' type='text' placeholder='Role Name'>");
                        sb.AppendLine("  <input type='submit' value='Add'>");
                        sb.AppendLine("</form>");

                        return sb.ToString();
                }

                // minimal HTML escaping for safety in templates
                private static string Escape(string? s)
                {
                        if (string.IsNullOrEmpty(s)) return string.Empty;
                        return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&#39;");
                }
        }
}