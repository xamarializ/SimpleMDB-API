namespace SimpleMDB;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using SimpleMDB.shared;

public class MySqlMovieRepository : IMovieRepository
{
    private readonly string connectionString;

        public MySqlMovieRepository(string connectionString)
        {
            this.connectionString = connectionString;
            Init(); // ← esto es lo que crea la tabla
        }

    
        private void Init()
        {
            using var dbc = OpenDb();
            using var cmd = dbc.CreateCommand();

            cmd.CommandText = @"
                CREATE DATABASE IF NOT EXISTS simplemdb;
                USE simplemdb;
                CREATE TABLE IF NOT EXISTS Movies (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    title VARCHAR(64) CHARACTER SET utf8mb4 NOT NULL,
                    year VARCHAR(64) CHARACTER SET utf8mb4 NOT NULL,
                    description VARCHAR(4096) CHARACTER SET utf8mb4,
                    rating FLOAT
                );
            ";
            cmd.ExecuteNonQuery();
        }

    private  MySqlConnection OpenDb()
    {
        var dbc = new MySqlConnection(connectionString);
        dbc.Open();
        return dbc;
    }

    public async Task<PagedResult<Movie>> ReadAll(int page, int size)
    {
        using var dbc = OpenDb();
        try
        {
            var csb = new MySqlConnectionStringBuilder(connectionString);
            Console.WriteLine($"MySqlMovieRepository: connecting to server={csb.Server}, database={csb.Database}");
        }
        catch
        {
            Console.WriteLine("MySqlMovieRepository: could not parse connection string for logging");
        }

        using var countCmd = dbc.CreateCommand();
        countCmd.CommandText = "SELECT COUNT(*) FROM simplemdb.Movies";
        var totalCountObj = await countCmd.ExecuteScalarAsync();
        int totalCount = Convert.ToInt32(totalCountObj);

        using var cmd = dbc.CreateCommand();
        cmd.CommandText = "SELECT *FROM Movies LIMIT @Offset, @Limit";
        cmd.Parameters.AddWithValue("@Offset", (page - 1) * size);
        cmd.Parameters.AddWithValue("@Limit", size);

        using var reader = await cmd.ExecuteReaderAsync();
        var movies = new List<Movie>();

    while (await reader.ReadAsync())
        {
            var idVal = reader.GetInt32(reader.GetOrdinal("id"));
            var first = reader.IsDBNull(reader.GetOrdinal("title")) ? string.Empty : reader.GetString(reader.GetOrdinal("title"));
            var last = reader.IsDBNull(reader.GetOrdinal("year")) ? string.Empty : reader.GetString(reader.GetOrdinal("year"));
            var description = reader.IsDBNull(reader.GetOrdinal("description")) ? string.Empty : reader.GetString(reader.GetOrdinal("description"));
            var rating = reader.IsDBNull(reader.GetOrdinal("rating")) ? 0f : reader.GetFloat(reader.GetOrdinal("rating"));

            movies.Add(new Movie(idVal, first, last, description, rating));
        }

        Console.WriteLine($"ReadAll: totalCount={totalCount}, returned={movies.Count}");

        return new PagedResult<Movie>(movies, totalCount);
    }

    public async Task<Movie?> Create(Movie movie)
    {
        using var dbc = OpenDb();

        using var cmd = dbc.CreateCommand();
        cmd.CommandText = @"
        INSERT INTO simplemdb.Movies (title, year, description, rating) 
        VALUES (@title, @year, @description, @rating); 
        SELECT LAST_INSERT_ID();";
        cmd.Parameters.AddWithValue("@title", movie.Title ?? string.Empty);
        cmd.Parameters.AddWithValue("@year", movie.Year ?? string.Empty);
        cmd.Parameters.AddWithValue("@description", movie.Description ?? string.Empty);
        cmd.Parameters.AddWithValue("@rating", movie.Rating);

        var idObj = await cmd.ExecuteScalarAsync();
    movie.Id = Convert.ToInt32(idObj);

        return movie;
    }

    public async Task<Movie?> Read(int id)
    {
        using var dbc = OpenDb();

        using var cmd = dbc.CreateCommand();
    cmd.CommandText = "SELECT id, title, year, description, rating FROM simplemdb.Movies WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var idVal = reader.GetInt32(reader.GetOrdinal("id"));
            var first = reader.IsDBNull(reader.GetOrdinal("title")) ? string.Empty : reader.GetString(reader.GetOrdinal("title"));
            var last = reader.IsDBNull(reader.GetOrdinal("year")) ? string.Empty : reader.GetString(reader.GetOrdinal("year"));
            var description = reader.IsDBNull(reader.GetOrdinal("description")) ? string.Empty : reader.GetString(reader.GetOrdinal("description"));
            var rating = reader.IsDBNull(reader.GetOrdinal("rating")) ? 0f : reader.GetFloat(reader.GetOrdinal("rating"));

            return new Movie(idVal, first, last, description, rating);
        }

        return null;
    }

    public async Task<Movie?> Update(int id, Movie newMovie)
    {
        using var dbc = OpenDb();

        using var cmd = dbc.CreateCommand();
        cmd.CommandText = @"UPDATE simplemdb.Movies SET 
            title = @title,
            year = @year,
            description = @description,
            rating = @rating
        WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@title", newMovie.Title ?? string.Empty);
        cmd.Parameters.AddWithValue("@year", newMovie.Year ?? string.Empty);
        cmd.Parameters.AddWithValue("@description", newMovie.Description ?? string.Empty);
        cmd.Parameters.AddWithValue("@rating", newMovie.Rating);

        var affected = Convert.ToInt32(await cmd.ExecuteNonQueryAsync());
        if (affected > 0)
        {
            newMovie.Id = id;
            return newMovie;
        }
        return null;
    }

    public async Task<Movie?> Delete(int id)
    {
        using var dbc = OpenDb();

        // Read the movie first so we can return it if deleted
        var movie = await Read(id);

        using var cmd = dbc.CreateCommand();
    cmd.CommandText = "DELETE FROM simplemdb.Movies WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        var affected = Convert.ToInt32(await cmd.ExecuteNonQueryAsync());
        return affected > 0 ? movie : null;
    }
}
