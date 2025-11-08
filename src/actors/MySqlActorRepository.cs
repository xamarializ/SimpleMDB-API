namespace SimpleMDB;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using SimpleMDB.shared;

public class MySqlActorRepository : IActorRepository
{
    private readonly string connectionString;

        public MySqlActorRepository(string connectionString)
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
                CREATE TABLE IF NOT EXISTS Actors (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    firstname VARCHAR(64) CHARACTER SET utf8mb4 NOT NULL,
                    lastname VARCHAR(64) CHARACTER SET utf8mb4 NOT NULL,
                    bio VARCHAR(4096) CHARACTER SET utf8mb4,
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

    public async Task<PagedResult<Actor>> ReadAll(int page, int size)
    {
        using var dbc = OpenDb();
        try
        {
            var csb = new MySqlConnectionStringBuilder(connectionString);
            Console.WriteLine($"MySqlActorRepository: connecting to server={csb.Server}, database={csb.Database}");
        }
        catch
        {
            Console.WriteLine("MySqlActorRepository: could not parse connection string for logging");
        }

        using var countCmd = dbc.CreateCommand();
        countCmd.CommandText = "SELECT COUNT(*) FROM simplemdb.Actors";
        var totalCountObj = await countCmd.ExecuteScalarAsync();
        int totalCount = Convert.ToInt32(totalCountObj);

        using var cmd = dbc.CreateCommand();
        cmd.CommandText = "SELECT *FROM Actors LIMIT @Offset, @Limit";
        cmd.Parameters.AddWithValue("@Offset", (page - 1) * size);
        cmd.Parameters.AddWithValue("@Limit", size);

        using var reader = await cmd.ExecuteReaderAsync();
        var actors = new List<Actor>();

    while (await reader.ReadAsync())
        {
            var idVal = reader.GetInt32(reader.GetOrdinal("id"));
            var first = reader.IsDBNull(reader.GetOrdinal("firstname")) ? string.Empty : reader.GetString(reader.GetOrdinal("firstname"));
            var last = reader.IsDBNull(reader.GetOrdinal("lastname")) ? string.Empty : reader.GetString(reader.GetOrdinal("lastname"));
            var bio = reader.IsDBNull(reader.GetOrdinal("bio")) ? string.Empty : reader.GetString(reader.GetOrdinal("bio"));
            var rating = reader.IsDBNull(reader.GetOrdinal("rating")) ? 0f : reader.GetFloat(reader.GetOrdinal("rating"));

            actors.Add(new Actor(idVal, first, last, bio, rating));
        }

        Console.WriteLine($"ReadAll: totalCount={totalCount}, returned={actors.Count}");

        return new PagedResult<Actor>(actors, totalCount);
    }

    public async Task<Actor?> Create(Actor actor)
    {
        using var dbc = OpenDb();

        using var cmd = dbc.CreateCommand();
        cmd.CommandText = @"
        INSERT INTO simplemdb.Actors (firstname, lastname, bio, rating) 
        VALUES (@firstname, @lastname, @bio, @rating); 
        SELECT LAST_INSERT_ID();";
        cmd.Parameters.AddWithValue("@firstname", actor.Firstname ?? string.Empty);
        cmd.Parameters.AddWithValue("@lastname", actor.Lastname ?? string.Empty);
        cmd.Parameters.AddWithValue("@bio", actor.Bio ?? string.Empty);
        cmd.Parameters.AddWithValue("@rating", actor.Rating);

        var idObj = await cmd.ExecuteScalarAsync();
    actor.Id = Convert.ToInt32(idObj);

        return actor;
    }

    public async Task<Actor?> Read(int id)
    {
        using var dbc = OpenDb();

        using var cmd = dbc.CreateCommand();
    cmd.CommandText = "SELECT id, firstname, lastname, bio, rating FROM simplemdb.Actors WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var idVal = reader.GetInt32(reader.GetOrdinal("id"));
            var first = reader.IsDBNull(reader.GetOrdinal("firstname")) ? string.Empty : reader.GetString(reader.GetOrdinal("firstname"));
            var last = reader.IsDBNull(reader.GetOrdinal("lastname")) ? string.Empty : reader.GetString(reader.GetOrdinal("lastname"));
            var bio = reader.IsDBNull(reader.GetOrdinal("bio")) ? string.Empty : reader.GetString(reader.GetOrdinal("bio"));
            var rating = reader.IsDBNull(reader.GetOrdinal("rating")) ? 0f : reader.GetFloat(reader.GetOrdinal("rating"));

            return new Actor(idVal, first, last, bio, rating);
        }

        return null;
    }

    public async Task<Actor?> Update(int id, Actor newActor)
    {
        using var dbc = OpenDb();

        using var cmd = dbc.CreateCommand();
        cmd.CommandText = @"UPDATE simplemdb.Actors SET 
            firstname = @firstname,
            lastname = @lastname,
            bio = @bio,
            rating = @rating
        WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@firstname", newActor.Firstname ?? string.Empty);
        cmd.Parameters.AddWithValue("@lastname", newActor.Lastname ?? string.Empty);
        cmd.Parameters.AddWithValue("@bio", newActor.Bio ?? string.Empty);
        cmd.Parameters.AddWithValue("@rating", newActor.Rating);

        var affected = Convert.ToInt32(await cmd.ExecuteNonQueryAsync());
        if (affected > 0)
        {
            newActor.Id = id;
            return newActor;
        }
        return null;
    }

    public async Task<Actor?> Delete(int id)
    {
        using var dbc = OpenDb();

        // Read the actor first so we can return it if deleted
        var actor = await Read(id);

        using var cmd = dbc.CreateCommand();
    cmd.CommandText = "DELETE FROM simplemdb.Actors WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        var affected = Convert.ToInt32(await cmd.ExecuteNonQueryAsync());
        return affected > 0 ? actor : null;
    }
}
