namespace SimpleMDB;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using SimpleMDB.shared;

public class MySqlUserRepository : IUserRepository
{
    private readonly string connectionString;

    public MySqlUserRepository(string connectionString)
    {
        this.connectionString = connectionString;
        Init(); // crea la base de datos y tabla si no existen
    }

    private void Init()
    {
        using var dbc = OpenDb();
        using var cmd = dbc.CreateCommand();

            cmd.CommandText = @"
            CREATE DATABASE IF NOT EXISTS simplemdb;
            USE simplemdb;
            CREATE TABLE IF NOT EXISTS Users (
                id INT AUTO_INCREMENT PRIMARY KEY,
                username VARCHAR(64) CHARACTER SET utf8mb4 NOT NULL UNIQUE,
                password VARCHAR(255) CHARACTER SET utf8mb4 NOT NULL,
                role ENUM('admin','editor','user','viewer') NOT NULL,
                rating FLOAT DEFAULT 0
            );
        ";
        cmd.ExecuteNonQuery();
    }

    private MySqlConnection OpenDb()
    {
        var dbc = new MySqlConnection(connectionString);
        dbc.Open();
        return dbc;
    }

    public async Task<PagedResult<User>> ReadAll(int page, int size)
    {
        using var dbc = OpenDb();

        using var countCmd = dbc.CreateCommand();
        countCmd.CommandText = "SELECT COUNT(*) FROM simplemdb.Users";
        var totalCountObj = await countCmd.ExecuteScalarAsync();
        int totalCount = Convert.ToInt32(totalCountObj);

    using var cmd = dbc.CreateCommand();
    cmd.CommandText = "SELECT id, username, password, role, rating FROM Users LIMIT @Offset, @Limit";
        cmd.Parameters.AddWithValue("@Offset", (page - 1) * size);
        cmd.Parameters.AddWithValue("@Limit", size);

        using var reader = await cmd.ExecuteReaderAsync();
        var users = new List<User>();

        while (await reader.ReadAsync())
        {
            var idVal = reader.GetInt32(reader.GetOrdinal("id"));
            var username = reader.IsDBNull(reader.GetOrdinal("username")) ? string.Empty : reader.GetString(reader.GetOrdinal("username"));
            var password = reader.IsDBNull(reader.GetOrdinal("password")) ? string.Empty : reader.GetString(reader.GetOrdinal("password"));
            var role = reader.IsDBNull(reader.GetOrdinal("role")) ? string.Empty : reader.GetString(reader.GetOrdinal("role"));
            var rating = reader.IsDBNull(reader.GetOrdinal("rating")) ? 0f : reader.GetFloat(reader.GetOrdinal("rating"));

            users.Add(new User(idVal, username, password, role, rating));
        }

        return new PagedResult<User>(users, totalCount);
    }

    public async Task<User?> Create(User user)
    {
        using var dbc = OpenDb();

        using var cmd = dbc.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO simplemdb.Users (username, password, role, rating) 
            VALUES (@username, @password, @role, @rating); 
            SELECT LAST_INSERT_ID();";
        cmd.Parameters.AddWithValue("@username", user.Username ?? string.Empty);
        cmd.Parameters.AddWithValue("@password", user.Password ?? string.Empty);
    // no salt column
        cmd.Parameters.AddWithValue("@role", user.Role ?? string.Empty);
        cmd.Parameters.AddWithValue("@rating", user.Rating);

        var idObj = await cmd.ExecuteScalarAsync();
        user.Id = Convert.ToInt32(idObj);

        return user;
    }

    public async Task<User?> Read(int id)
    {
        using var dbc = OpenDb();

    using var cmd = dbc.CreateCommand();
    cmd.CommandText = "SELECT id, username, password, role, rating FROM simplemdb.Users WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var idVal = reader.GetInt32(reader.GetOrdinal("id"));
            var username = reader.IsDBNull(reader.GetOrdinal("username")) ? string.Empty : reader.GetString(reader.GetOrdinal("username"));
            var password = reader.IsDBNull(reader.GetOrdinal("password")) ? string.Empty : reader.GetString(reader.GetOrdinal("password"));
            var role = reader.IsDBNull(reader.GetOrdinal("role")) ? string.Empty : reader.GetString(reader.GetOrdinal("role"));
            var rating = reader.IsDBNull(reader.GetOrdinal("rating")) ? 0f : reader.GetFloat(reader.GetOrdinal("rating"));

            return new User(idVal, username, password, role, rating);
        }

        return null;
    }

    public async Task<User?> Update(int id, User newUser)
    {
        using var dbc = OpenDb();

        using var cmd = dbc.CreateCommand();
        cmd.CommandText = @"
            UPDATE simplemdb.Users SET 
                username = @username,
                password = @password,
                -- no salt column
                role = @role,
                rating = @rating
            WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@username", newUser.Username ?? string.Empty);
        cmd.Parameters.AddWithValue("@password", newUser.Password ?? string.Empty);
    // no salt parameter
        cmd.Parameters.AddWithValue("@role", newUser.Role ?? string.Empty);
        cmd.Parameters.AddWithValue("@rating", newUser.Rating);

        var affected = Convert.ToInt32(await cmd.ExecuteNonQueryAsync());
        if (affected > 0)
        {
            newUser.Id = id;
            return newUser;
        }
        return null;
    }

    public async Task<User?> Delete(int id)
    {
        using var dbc = OpenDb();

        var user = await Read(id);

        using var cmd = dbc.CreateCommand();
    cmd.CommandText = "DELETE FROM simplemdb.Users WHERE id = @id";
        cmd.Parameters.AddWithValue("@id", id);

        var affected = Convert.ToInt32(await cmd.ExecuteNonQueryAsync());
        return affected > 0 ? user : null;
    }

    // Método requerido por IUserRepository
    public async Task<User?> GetUserByUsername(string username)
    {
        using var dbc = OpenDb();

        using var cmd = dbc.CreateCommand();
    cmd.CommandText = "SELECT id, username, password, role, rating FROM simplemdb.Users WHERE username = @username";
        cmd.Parameters.AddWithValue("@username", username);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var idVal = reader.GetInt32(reader.GetOrdinal("id"));
            var usernameVal = reader.IsDBNull(reader.GetOrdinal("username")) ? string.Empty : reader.GetString(reader.GetOrdinal("username"));
            var passwordVal = reader.IsDBNull(reader.GetOrdinal("password")) ? string.Empty : reader.GetString(reader.GetOrdinal("password"));
            var roleVal = reader.IsDBNull(reader.GetOrdinal("role")) ? string.Empty : reader.GetString(reader.GetOrdinal("role"));
            var ratingVal = reader.IsDBNull(reader.GetOrdinal("rating")) ? 0f : reader.GetFloat(reader.GetOrdinal("rating"));

            return new User(idVal, usernameVal, passwordVal, roleVal, ratingVal);
        }

        return null;
    }
}
