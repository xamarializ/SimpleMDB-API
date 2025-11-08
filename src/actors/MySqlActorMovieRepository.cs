namespace SimpleMDB;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using SimpleMDB.shared;

public class MySqlActorMovieRepository : IActorMovieRepository
{
    private readonly string connectionString;

    public MySqlActorMovieRepository(string connectionString)
    {
        this.connectionString = connectionString;
        Init(); // ← crea la base de datos y la tabla
    }

    private void Init()
    {
        using var dbc = OpenDb();

        // Crear base de datos si no existe
        using (var cmd = dbc.CreateCommand())
        {
            cmd.CommandText = "CREATE DATABASE IF NOT EXISTS simplemdb;";
            cmd.ExecuteNonQuery();
        }

        // Seleccionar la base de datos
        using (var cmd = dbc.CreateCommand())
        {
            cmd.CommandText = "USE simplemdb;";
            cmd.ExecuteNonQuery();
        }

        // Crear tabla ActorMovies correctamente
        using (var cmd = dbc.CreateCommand())
        {
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS ActorMovies (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    ActorId INT NOT NULL,
                    MovieId INT NOT NULL,
                    Rolename VARCHAR(64) CHARACTER SET utf8mb4 NOT NULL,
                    CONSTRAINT fk_actor FOREIGN KEY (ActorId) REFERENCES Actor(Id) ON DELETE CASCADE,
                    CONSTRAINT fk_movie FOREIGN KEY (MovieId) REFERENCES Movie(Id) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
            ";
            cmd.ExecuteNonQuery();
        }
    }

    private MySqlConnection OpenDb()
    {
        var dbc = new MySqlConnection(connectionString);
        dbc.Open();
        return dbc;
    }

    // ------------------------------
    // Métodos con firmas exactas de la interfaz
    // ------------------------------

    public Task<PagedResult<(ActorMovie, Movie)>> ReadAllMoviesByActor(int actorId, int page, int size)
    {
        return Task.FromException<PagedResult<(ActorMovie, Movie)>>(new NotImplementedException());
    }

    public Task<PagedResult<(ActorMovie, Actor)>> ReadAllActorsByMovie(int movieId, int page, int size)
    {
        return Task.FromException<PagedResult<(ActorMovie, Actor)>>(new NotImplementedException());
    }

    public Task<List<Actor>> ReadAllActors()
    {
        return Task.FromException<List<Actor>>(new NotImplementedException());
    }

    public Task<List<Movie>> ReadAllMovies()
    {
        return Task.FromException<List<Movie>>(new NotImplementedException());
    }

    public Task<ActorMovie?> Create(int actorId, int movieId, string roleName)
    {
        return Task.FromException<ActorMovie?>(new NotImplementedException());
    }

    public Task<ActorMovie?> Delete(int id)
    {
        return Task.FromException<ActorMovie?>(new NotImplementedException());
    }
}
