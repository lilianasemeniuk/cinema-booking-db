using Cinema.Api.Models;
using Dapper;
using Npgsql;

namespace Cinema.Api.Repositories;

public class MovieRepository
{
    private readonly string _connectionString;

    public MovieRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Cinema")!;
    }

    public List<Movie> GetAll()
    {
        using var connection = new NpgsqlConnection(_connectionString);

        string sql = @"
            SELECT movie_id, title, duration_min, age_rating
            FROM movie
            ORDER BY movie_id";

        return connection.Query<Movie>(sql).ToList();
    }
}