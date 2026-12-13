using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Cinema.Tests;

public static class TestDatabase
{
    private const string ServerConnectionString =
        "Host=localhost;Port=5433;Database=postgres;Username=cinema;Password=cinema";

    public const string ConnectionString =
        "Host=localhost;Port=5433;Database=cinema_test;Username=cinema;Password=cinema";

    public static void Reset()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        CreateDatabaseIfMissing();

        using var connection = new NpgsqlConnection(ConnectionString);
        connection.Open();

        connection.Execute("DROP SCHEMA public CASCADE; CREATE SCHEMA public;");

        foreach (string file in GetMigrationFiles())
        {
            connection.Execute(File.ReadAllText(file));
        }
    }

    public static IConfiguration CreateConfiguration()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Cinema"] = ConnectionString
            })
            .Build();
    }

    public static int Count(string sql)
    {
        using var connection = new NpgsqlConnection(ConnectionString);
        return connection.ExecuteScalar<int>(sql);
    }

    private static void CreateDatabaseIfMissing()
    {
        using var connection = new NpgsqlConnection(ServerConnectionString);

        int exists = connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM pg_database WHERE datname = 'cinema_test'");

        if (exists == 0)
            connection.Execute("CREATE DATABASE cinema_test");
    }

    private static string[] GetMigrationFiles()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);

        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "migrations")))
            dir = dir.Parent;

        if (dir == null)
            throw new Exception("Папку migrations не знайдено");

        return Directory.GetFiles(Path.Combine(dir.FullName, "migrations"), "V*.sql")
            .OrderBy(f => f)
            .ToArray();
    }
}