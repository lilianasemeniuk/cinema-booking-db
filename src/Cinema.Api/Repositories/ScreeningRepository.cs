using Cinema.Api.Models;
using Dapper;
using Npgsql;

namespace Cinema.Api.Repositories;

public class ScreeningRepository
{
    private readonly string _connectionString;

    public ScreeningRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Cinema")!;
    }

    public List<ScreeningInfo> GetByMovie(int movieId, int page, int pageSize)
    {
        using var connection = new NpgsqlConnection(_connectionString);

        string sql = @"
            SELECT s.screening_id, m.title, h.hall_name, s.start_time, s.base_price
            FROM screening s
            JOIN movie m ON s.movie_id = m.movie_id
            JOIN hall h  ON s.hall_id  = h.hall_id
            WHERE s.movie_id = @MovieId
            ORDER BY s.start_time
            LIMIT @PageSize OFFSET @Offset";

        return connection.Query<ScreeningInfo>(sql, new
        {
            MovieId = movieId,
            PageSize = pageSize,
            Offset = (page - 1) * pageSize
        }).ToList();
    }
}