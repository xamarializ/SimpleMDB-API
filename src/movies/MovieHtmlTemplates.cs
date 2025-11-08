namespace SimpleMDB.shared;

public static class MovieHtmlTemplates
{
    public static string ViewAllMoviesGet(List<Movie> movies, int movieCount, int page, int size)
    {
        int pageCount = (int)Math.Ceiling((double)movieCount / size);

        string rows = "";

        foreach (var movie in movies)
        {
            rows += $@"
            <tr>
                <td>{movie.Id}</td>
                <td>{movie.Title}</td>
                <td>{movie.Year}</td>
                <td>{movie.Description}</td>
                <td>{movie.Rating}</td>
                <td><a href=""/movies/view?mid={movie.Id}"">View</a></td>
                <td><a href=""/movies/edit?mid={movie.Id}"">Edit</a></td>
                <td><a href=""/movies/actors?mid={movie.Id}"">Actors</a></td>
                <td>
                    <form action=""/movies/remove?mid={movie.Id}"" method=""POST"" onsubmit=""return confirm('Are you sure you want to delete this movie?')"">
                        <input type=""submit"" value=""Remove"">
                    </form>
                </td>
            </tr>
            ";
        }

        string pDisable = (page > 1).ToString().ToLower();
        string nDisable = (page < pageCount ).ToString().ToLower();

        string html = $@"
             <div class=""add"">
                <a href=""/movies/add"">Add New Movie</a>
             </div>
             <table class=""viewall"">
               <thead>        
                    <th>ID</th>
                    <th>Title</th>
                    <th>Year</th>
                    <th>Description</th>
                    <th>Rating</th>
                    <th>View</th>
                    <th>Edit</th>
                    <th>Remove</th>
               </thead>
               <tbody>
                {rows}
               </tbody>
             </table>
            <div class=""pagination"">
                {(page > 1 ? $@"<a href=""?page=1&size={size}"">First</a>" : "<span>First</span>")}
                {(page > 1 ? $@"<a href=""?page={page - 1}&size={size}"">Prev</a>" : "<span>Prev</span>")}
                <span>{page} / {pageCount}</span>
                {(page < pageCount ? $@"<a href=""?page={page + 1}&size={size}"">Next</a>" : "<span>Next</span>")}
                {(page < pageCount ? $@"<a href=""?page={pageCount}&size={size}"">Last</a>" : "<span>Last</span>")}
            </div>
            ";

        return html;
    }
        // AddMoviesGet
    public static string AddGetHtml(string title, string year, string rating, string description)
    {
        string html = $@"
            <form class=""addform"" action=""/movies/add"" method=""POST"">
                <label for=""title"">Title</label>
                <input id=""title"" name=""title"" type=""text"" placeholder=""Title"" value=""{title}"">
                <label for=""year"">Year</label>
                <input id=""year"" name=""year"" type=""text"" placeholder=""Year"" value=""{year}"">
                <label for=""description"">description</label>
                <input id=""description"" name=""description"" type=""text"" placeholder=""Description"" value=""{description}"">
                <label for=""rating"">Rating</label>              
                <input id=""rating"" name=""rating"" type=""range"" min=""0"" max=""10"" step=""0.1"" value=""{rating}"">
                <input type=""submit"" value=""Add"">
            </form>
        ";
        return html;
    }
        // ViewMoviesGet
    public static string ViewMovieGet(Movie movie)
    {
        string html = $@"
            <table border=""1"">
                <thead>
                    <th>Title</th>
                    <th>Year</th>
                    <th>Description</th>
                    <th>Rating</th>
                </thead>
                <tbody>
                    <tr>
                        <td>{movie.Id}</td>
                        <td>{movie.Title}</td>
                        <td>{movie.Year}</td>
                        <td>{movie.Description}</td>
                        <td>{movie.Rating}</td>
                    </tr>
                </tbody>
            </table>
        ";
        return html;
    }
        // EditMoviesGet
    public static string EditGet(int mid, Movie movie)
    {
        string html = $@"
            <form action=""/movies/edit?mid={mid}"" method=""POST"">
                <label for=""title"">Title</label>
                <input id=""title"" name=""title"" type=""text"" placeholder=""Title"" value=""{movie.Title}"">
                <label for=""year"">Year</label>
                <input id=""year"" name=""year"" type=""text"" placeholder=""Year"" value=""{movie.Year}"">
                <label for=""rating"">Rating</label>
                <input id=""rating"" name=""rating"" type=""range"" min=""0"" max=""10"" step=""0.1"" value=""{movie.Rating}"">
                <input type=""submit"" value=""Save"">
            </form>
        ";
        return html;
    }
}
