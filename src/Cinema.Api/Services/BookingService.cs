using Cinema.Api.Models;
using Cinema.Api.Repositories;
using Npgsql;

namespace Cinema.Api.Services;

public class BookingService
{
    private readonly string _connectionString;
    private readonly BookingRepository _repository;

    public BookingService(IConfiguration configuration, BookingRepository repository)
    {
        _connectionString = configuration.GetConnectionString("Cinema")!;
        _repository = repository;
    }

    public BookingDetails CreateBooking(CreateBookingRequest request)
    {
        BookingValidator.ValidateSeatIds(request.SeatIds);

        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        int bookingId;
        try
        {
            if (!_repository.IsCustomerActive(connection, transaction, request.CustomerId))
                throw new BookingException("Клієнта не знайдено або його видалено");

            Screening? screening = _repository.GetScreening(connection, transaction, request.ScreeningId);
            if (screening == null)
                throw new BookingException("Сеанс не знайдено");

            int seatsInHall = _repository.CountSeatsInHall(connection, transaction, request.SeatIds, screening.HallId);
            if (seatsInHall != request.SeatIds.Count)
                throw new BookingException("Деякі місця не існують або не належать залу цього сеансу");

            int takenSeats = _repository.CountTakenSeats(connection, transaction, screening.ScreeningId, request.SeatIds);
            if (takenSeats > 0)
                throw new BookingException("Деякі з обраних місць уже зайняті");

            bookingId = _repository.InsertBooking(connection, transaction, request.CustomerId);
            foreach (int seatId in request.SeatIds)
            {
                _repository.InsertTicket(connection, transaction, bookingId, screening.ScreeningId, seatId, screening.BasePrice);
            }

            transaction.Commit();
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            transaction.Rollback();
            throw new BookingException("Місце щойно зайняв інший клієнт, спробуйте ще раз");
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            transaction.Rollback();
            throw new BookingException("Пов'язаний запис не знайдено");
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return _repository.GetDetails(connection, bookingId)!;
    }

    public BookingDetails PayBooking(int bookingId, int expectedVersion)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            BookingDetails? current = _repository.GetBookingState(connection, transaction, bookingId);
            if (current == null)
                throw new BookingException("Бронювання не знайдено");

            if (current.Status != "created")
                throw new BookingException($"Оплатити неможливо: бронювання має статус '{current.Status}'");

            if (current.Version != expectedVersion)
                throw new BookingConflictException("Бронювання вже змінено іншим користувачем. Оновіть дані й спробуйте ще раз");

            int updatedRows = _repository.MarkAsPaid(connection, transaction, bookingId, expectedVersion);
            if (updatedRows == 0)
                throw new BookingConflictException("Бронювання вже змінено іншим користувачем. Оновіть дані й спробуйте ще раз");

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return _repository.GetDetails(connection, bookingId)!;
    }

    public bool CancelBooking(int bookingId)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            BookingDetails? current = _repository.GetBookingState(connection, transaction, bookingId);
            if (current == null)
            {
                transaction.Rollback();
                return false;
            }

            if (current.Status == "paid")
                throw new BookingException("Оплачене бронювання скасувати неможливо");

            int deletedRows = _repository.DeleteBooking(connection, transaction, bookingId);
            if (deletedRows == 0)
                throw new BookingConflictException("Бронювання вже змінено іншим користувачем. Оновіть дані й спробуйте ще раз");

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public BookingDetails? GetBooking(int bookingId)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        return _repository.GetDetails(connection, bookingId);
    }
}