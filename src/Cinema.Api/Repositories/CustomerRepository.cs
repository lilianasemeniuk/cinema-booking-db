using Cinema.Api.Models;
using Dapper;
using Npgsql;

namespace Cinema.Api.Repositories;

public class CustomerRepository
{
    private readonly string _connectionString;

    public CustomerRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Cinema")!;
    }

    public List<Customer> Search(string name, int page, int pageSize)
    {
        using var connection = new NpgsqlConnection(_connectionString);

        string sql = @"
            SELECT customer_id, full_name, email, phone, created_at, deleted_at
            FROM customer
            WHERE deleted_at IS NULL
              AND full_name ILIKE @Pattern
            ORDER BY full_name
            LIMIT @PageSize OFFSET @Offset";

        return connection.Query<Customer>(sql, new
        {
            Pattern = "%" + name + "%",
            PageSize = pageSize,
            Offset = (page - 1) * pageSize
        }).ToList();
    }
}