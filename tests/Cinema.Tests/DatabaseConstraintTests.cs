using Cinema.Api.Repositories;
using Dapper;
using Npgsql;

namespace Cinema.Tests;

public class DatabaseConstraintTests
{
    private readonly BookingRepository _repository = new BookingRepository();

    public DatabaseConstraintTests()
    {
        TestDatabase.Reset();
    }

    [Fact]
    public void Rollback_AfterUniqueViolation_RemovesAlreadyInsertedBooking()
    {
        using var connection = new NpgsqlConnection(TestDatabase.ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        int bookingId = _repository.InsertBooking(connection, transaction, 2);

        var ex = Assert.Throws<PostgresException>(
            () => _repository.InsertTicket(connection, transaction, bookingId, 1, 7, 150m));
        Assert.Equal(PostgresErrorCodes.UniqueViolation, ex.SqlState);

        transaction.Rollback();

        Assert.Equal(5, TestDatabase.Count("SELECT COUNT(*) FROM booking"));
    }

    [Fact]
    public void Commit_SavesBookingAndTicket()
    {
        using var connection = new NpgsqlConnection(TestDatabase.ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        int bookingId = _repository.InsertBooking(connection, transaction, 2);
        _repository.InsertTicket(connection, transaction, bookingId, 2, 1, 120m);

        transaction.Commit();

        Assert.Equal(6, TestDatabase.Count("SELECT COUNT(*) FROM booking"));
        Assert.Equal(11, TestDatabase.Count("SELECT COUNT(*) FROM ticket"));
    }

    [Fact]
    public void InsertBooking_UnknownCustomer_ViolatesForeignKey()
    {
        using var connection = new NpgsqlConnection(TestDatabase.ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        var ex = Assert.Throws<PostgresException>(
            () => _repository.InsertBooking(connection, transaction, 999));
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, ex.SqlState);

        transaction.Rollback();
    }

    [Fact]
    public void InsertTicket_ZeroPrice_ViolatesCheck()
    {
        using var connection = new NpgsqlConnection(TestDatabase.ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        var ex = Assert.Throws<PostgresException>(
            () => _repository.InsertTicket(connection, transaction, 1, 2, 1, 0m));
        Assert.Equal(PostgresErrorCodes.CheckViolation, ex.SqlState);

        transaction.Rollback();
    }

    [Fact]
    public void InsertSeat_UnknownSeatType_ViolatesCheck()
    {
        using var connection = new NpgsqlConnection(TestDatabase.ConnectionString);

        var ex = Assert.Throws<PostgresException>(() => connection.Execute(
            "INSERT INTO seat (hall_id, num_row, num_seat, seat_type) VALUES (1, 9, 9, 'luxury')"));
        Assert.Equal(PostgresErrorCodes.CheckViolation, ex.SqlState);
    }

    [Fact]
    public void InsertCustomer_DuplicateEmail_ViolatesUnique()
    {
        using var connection = new NpgsqlConnection(TestDatabase.ConnectionString);

        var ex = Assert.Throws<PostgresException>(() => connection.Execute(
            "INSERT INTO customer (full_name, email) VALUES ('Тестовий Клієнт', 'olena.koval@example.com')"));
        Assert.Equal(PostgresErrorCodes.UniqueViolation, ex.SqlState);
    }

    [Fact]
    public void DeleteBooking_CascadeDeletesItsTickets()
    {
        using var connection = new NpgsqlConnection(TestDatabase.ConnectionString);

        connection.Execute("DELETE FROM booking WHERE booking_id = 1");

        Assert.Equal(0, TestDatabase.Count("SELECT COUNT(*) FROM ticket WHERE booking_id = 1"));
        Assert.Equal(8, TestDatabase.Count("SELECT COUNT(*) FROM ticket"));
    }
}