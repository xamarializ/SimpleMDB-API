using System;
using System.Text;
using System.Collections.Generic;
using SimpleMDB.shared;

namespace SimpleMDB

{
public static class ActorHtmlTemplates
{
    public static string ViewAllActorsGet(List<Actor> actors, int totalCount, int page, int size)
    {
        int pageCount = (int)Math.Ceiling((double)totalCount / Math.Max(1, size));

        var rows = new StringBuilder();
        foreach (var actor in actors)
        {
            rows.AppendLine("<tr>");
            rows.AppendLine($"<td>{actor.Id}</td>");
            rows.AppendLine($"<td>{actor.Firstname}</td>");
            rows.AppendLine($"<td>{actor.Lastname}</td>");
            rows.AppendLine($"<td>{actor.Bio}</td>");
            rows.AppendLine($"<td>{actor.Rating}</td>");
            rows.AppendLine($"<td><a href=\"/actors/view?aid={actor.Id}\">View</a></td>");
            rows.AppendLine($"<td><a href=\"/actors/edit?aid={actor.Id}\">Edit</a></td>");
            rows.AppendLine("</tr>");
        }

    string canPrev = (page > 1).ToString().ToLower();
    string canNext = (page < pageCount).ToString().ToLower();

        var sb = new StringBuilder();
        sb.AppendLine($"<div class=\"add\">\n<a href=\"/actors/add\">Add New Actor</a>\n</div>");
        sb.AppendLine("<table class=\"viewall\">\n<thead>\n<th>ID</th>\n<th>First Name</th>\n<th>Last Name</th>\n<th>Bio</th>\n<th>Rating</th>\n<th>View</th>\n<th>Edit</th>\n</thead>\n<tbody>");
        sb.AppendLine(rows.ToString());
        sb.AppendLine("</tbody>\n</table>");
    sb.AppendLine("<div class=\"pagination\">\n" +
              $"<a href=\"?page=1&size={size}\" onclick=\"return {canPrev};\">First</a>\n" +
              $"<a href=\"?page={page - 1}&size={size}\" onclick=\"return {canPrev};\">Prev</a>\n" +
              $"<span>{page} / {pageCount}</span>\n" +
              $"<a href=\"?page={page + 1}&size={size}\" onclick=\"return {canNext};\">Next</a>\n" +
              $"<a href=\"?page={pageCount}&size={size}\" onclick=\"return {canNext};\">Last</a>\n</div>");

        return sb.ToString();
    }

    public static string ViewActorGet(Actor actor)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<table class=\"view\">\n<thead>\n<th>Id</th>\n<th>First Name</th>\n<th>Last Name</th>\n<th>Bio</th>\n<th>Rating</th>\n</thead>\n<tbody>");
        sb.AppendLine("<tr>");
        sb.AppendLine($"<td>{actor.Id}</td>");
        sb.AppendLine($"<td>{actor.Firstname}</td>");
        sb.AppendLine($"<td>{actor.Lastname}</td>");
        sb.AppendLine($"<td>{actor.Bio}</td>");
        sb.AppendLine($"<td>{actor.Rating}</td>");
        sb.AppendLine("</tr>");
        sb.AppendLine("</tbody>\n</table>");
        return sb.ToString();
    }

    public static string AddGetHtml(string firstname, string lastname, string rating, string bio)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<form class=\"addform\" action=\"/actors/add\" method=\"POST\">\n");
        sb.AppendLine($"<label for=\"firstname\">Firstname</label>\n<input id=\"firstname\" name=\"firstname\" value=\"{firstname}\" />\n");
        sb.AppendLine($"<label for=\"lastname\">Lastname</label>\n<input id=\"lastname\" name=\"lastname\" value=\"{lastname}\" />\n");
        sb.AppendLine($"<label for=\"rating\">Rating</label>\n<input id=\"rating\" name=\"rating\" value=\"{rating}\" />\n");
        sb.AppendLine($"<label for=\"bio\">Bio</label>\n<input id=\"bio\" name=\"bio\" value=\"{bio}\" />\n");
        sb.AppendLine("<input type=\"submit\" value=\"Add\">\n</form>");
        return sb.ToString();
    }

    public static string EditGet(int uid, Actor actor)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"<form class=\"editform\" action=\"/actors/edit?aid={uid}\" method=\"POST\">\n");
        sb.AppendLine($"<label for=\"firstname\">Firstname</label>\n<input id=\"firstname\" name=\"firstname\" value=\"{actor.Firstname}\" />\n");
        sb.AppendLine($"<label for=\"lastname\">Lastname</label>\n<input id=\"lastname\" name=\"lastname\" value=\"{actor.Lastname}\" />\n");
        sb.AppendLine($"<label for=\"rating\">Rating</label>\n<input id=\"rating\" name=\"rating\" value=\"{actor.Rating}\" />\n");
        sb.AppendLine($"<label for=\"bio\">Bio</label>\n<input id=\"bio\" name=\"bio\" value=\"{actor.Bio}\" />\n");
        sb.AppendLine("<input type=\"submit\" value=\"Edit\">\n</form>");
        return sb.ToString();
    }
}
}