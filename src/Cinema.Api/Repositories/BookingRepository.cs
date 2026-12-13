using Cinema.Api.Models;
using Dapper;
using Npgsql;

namespace Cinema.Api.Repositories;


public class BookingRepository
{
    public bool IsCustomerActive(NpgsqlConnection connection, NpgsqlTransaction transaction, int customerId)
    {
        string sql = @"
            SELECT COUNT(*) FROM customer
            WHERE customer_id = @CustomerId AND deleted_at IS NULL";

        int count = connection.ExecuteScalar<int>(sql, new { CustomerId = customerId }, transaction);
        return count > 0;
    }

    public Screening? GetScreening(NpgsqlConnection connection, NpgsqlTransaction transaction, int screeningId)
    {
        string sql = @"
            SELECT screening_id, movie_id, hall_id, start_time, base_price
            FROM screening
            WHERE screening_id = @ScreeningId";

        return connection.QuerySingleOrDefault<Screening>(sql, new { ScreeningId = screeningId }, transaction);
    }

    public int CountSeatsInHall(NpgsqlConnection connection, NpgsqlTransaction transaction, List<int> seatIds, int hallId)
    {
        string sql = @"
            SELECT COUNT(*) FROM seat
            WHERE seat_id = ANY(@SeatIds) AND hall_id = @HallId";

        return connection.ExecuteScalar<int>(sql, new { SeatIds = seatIds.ToArray(), HallId = hallId }, transaction);
    }

    public int CountTakenSeats(NpgsqlConnection connection, NpgsqlTransaction transaction, int screeningId, List<int> seatIds)
    {
        string sql = @"
            SELECT COUNT(*) FROM ticket
            WHERE screening_id = @ScreeningId AND seat_id = ANY(@SeatIds)";

        return connection.ExecuteScalar<int>(sql, new { ScreeningId = screeningId, SeatIds = seatIds.ToArray() }, transaction);
    }

    public int InsertBooking(NpgsqlConnection connection, NpgsqlTransaction transaction, int customerId)
    {
        string sql = @"
            INSERT INTO booking (customer_id)
            VALUES (@CustomerId)
            RETURNING booking_id";

        return connection.ExecuteScalar<int>(sql, new { CustomerId = customerId }, transaction);
    }

    public void InsertTicket(NpgsqlConnection connection, NpgsqlTransaction transaction,
        int bookingId, int screeningId, int seatId, decimal price)
    {
        string sql = @"
            INSERT INTO ticket (booking_id, screening_id, seat_id, price)
            VALUES (@BookingId, @ScreeningId, @SeatId, @Price)";

        connection.Execute(sql, new { BookingId = bookingId, ScreeningId = screeningId, SeatId = seatId, Price = price }, transaction);
    }

    public BookingDetails? GetBookingState(NpgsqlConnection connection, NpgsqlTransaction transaction, int bookingId)
    {
        string sql = @"
            SELECT booking_id, customer_id, status, version, created_at
            FROM booking
            WHERE booking_id = @BookingId";

        return connection.QuerySingleOrDefault<BookingDetails>(sql, new { BookingId = bookingId }, transaction);
    }

    public int MarkAsPaid(NpgsqlConnection connection, NpgsqlTransaction transaction, int bookingId, int expectedVersion)
    {
        string sql = @"
            UPDATE booking
            SET status = 'paid', version = version + 1
            WHERE booking_id = @BookingId
              AND version = @ExpectedVersion
              AND status = 'created'";

        return connection.Execute(sql, new { BookingId = bookingId, ExpectedVersion = expectedVersion }, transaction);
    }

    public int DeleteBooking(NpgsqlConnection connection, NpgsqlTransaction transaction, int bookingId)
    {
        string sql = @"
            DELETE FROM booking
            WHERE booking_id = @BookingId
              AND status <> 'paid'";

        return connection.Execute(sql, new { BookingId = bookingId }, transaction);
    }

    public BookingDetails? GetDetails(NpgsqlConnection connection, int bookingId)
    {
        string bookingSql = @"
            SELECT booking_id, customer_id, status, version, created_at
            FROM booking
            WHERE booking_id = @BookingId";

        var booking = connection.QuerySingleOrDefault<BookingDetails>(bookingSql, new { BookingId = bookingId });
        if (booking == null)
            return null;

        string ticketsSql = @"
            SELECT t.ticket_id, t.screening_id, t.seat_id, st.num_row, st.num_seat, st.seat_type, t.price
            FROM ticket t
            JOIN seat st ON st.seat_id = t.seat_id
            WHERE t.booking_id = @BookingId
            ORDER BY st.num_row, st.num_seat";

        booking.Tickets = connection.Query<TicketInfo>(ticketsSql, new { BookingId = bookingId }).ToList();
        booking.TotalPrice = booking.Tickets.Sum(t => t.Price);
        return booking;
    }
}