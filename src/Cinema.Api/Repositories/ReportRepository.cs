using Cinema.Api.Models;
using Dapper;
using Npgsql;

namespace Cinema.Api.Repositories;

public class ReportRepository
{
    private readonly string _connectionString;

    public ReportRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Cinema")!;
    }

    public List<MovieStats> GetMovieStats()
    {
        using var connection = new NpgsqlConnection(_connectionString);

        string sql = @"
            WITH paid_tickets AS (
                SELECT t.screening_id, t.price
                FROM ticket t
                JOIN booking b ON b.booking_id = t.booking_id
                WHERE b.status = 'paid'
            ),
            screening_stats AS (
                SELECT s.movie_id,
                       COUNT(pt.price) AS tickets_sold,
                       COALESCE(SUM(pt.price), 0) AS revenue,
                       (SELECT COUNT(*) FROM seat st WHERE st.hall_id = s.hall_id) AS capacity
                FROM screening s
                LEFT JOIN paid_tickets pt ON pt.screening_id = s.screening_id
                GROUP BY s.screening_id, s.movie_id, s.hall_id
            )
            SELECT m.title,
                   COUNT(*)::int AS screenings,
                   SUM(ss.tickets_sold)::int AS tickets_sold,
                   SUM(ss.revenue) AS revenue,
                   ROUND(100.0 * SUM(ss.tickets_sold) / SUM(ss.capacity), 1) AS occupancy_percent,
                   RANK() OVER (ORDER BY SUM(ss.revenue) DESC)::int AS revenue_rank
            FROM screening_stats ss
            JOIN movie m ON m.movie_id = ss.movie_id
            GROUP BY m.movie_id, m.title
            ORDER BY revenue_rank, m.title";

        return connection.Query<MovieStats>(sql).ToList();
    }
}