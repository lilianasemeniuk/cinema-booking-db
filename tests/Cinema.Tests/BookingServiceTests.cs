using Cinema.Api.Models;
using Cinema.Api.Repositories;
using Cinema.Api.Services;

namespace Cinema.Tests;

public class BookingServiceTests
{
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        TestDatabase.Reset();
        _service = new BookingService(TestDatabase.CreateConfiguration(), new BookingRepository());
    }

    private static CreateBookingRequest Request(int customerId, int screeningId, params int[] seatIds)
    {
        return new CreateBookingRequest
        {
            CustomerId = customerId,
            ScreeningId = screeningId,
            SeatIds = seatIds.ToList()
        };
    }


    [Fact]
    public void CreateBooking_ValidRequest_ReturnsFullBooking()
    {
        BookingDetails booking = _service.CreateBooking(Request(2, 2, 5, 6));

        Assert.Equal(6, booking.BookingId);
        Assert.Equal("created", booking.Status);
        Assert.Equal(1, booking.Version);
        Assert.Equal(2, booking.Tickets.Count);
        Assert.Equal(240m, booking.TotalPrice);
        Assert.Equal(6, TestDatabase.Count("SELECT COUNT(*) FROM booking"));
    }

    [Fact]
    public void CreateBooking_TakenSeat_ThrowsAndSavesNothing()
    {
        var ex = Assert.Throws<BookingException>(
            () => _service.CreateBooking(Request(2, 1, 6, 7)));

        Assert.Equal("Деякі з обраних місць уже зайняті", ex.Message);

        Assert.Equal(5, TestDatabase.Count("SELECT COUNT(*) FROM booking"));
        Assert.Equal(10, TestDatabase.Count("SELECT COUNT(*) FROM ticket"));
        Assert.Equal(0, TestDatabase.Count(
            "SELECT COUNT(*) FROM ticket WHERE screening_id = 1 AND seat_id = 6"));
    }

    [Fact]
    public void CreateBooking_SeatFromAnotherHall_Throws()
    {
        var ex = Assert.Throws<BookingException>(
            () => _service.CreateBooking(Request(2, 1, 16)));

        Assert.Equal("Деякі місця не існують або не належать залу цього сеансу", ex.Message);
    }

    [Fact]
    public void CreateBooking_DeletedCustomer_Throws()
    {
        var ex = Assert.Throws<BookingException>(
            () => _service.CreateBooking(Request(5, 2, 1)));

        Assert.Equal("Клієнта не знайдено або його видалено", ex.Message);
    }

    [Fact]
    public void CreateBooking_UnknownScreening_Throws()
    {
        var ex = Assert.Throws<BookingException>(
            () => _service.CreateBooking(Request(2, 999, 1)));

        Assert.Equal("Сеанс не знайдено", ex.Message);
    }

    [Fact]
    public void CreateBooking_EmptySeatList_ThrowsAndSavesNothing()
    {
        Assert.Throws<BookingException>(
            () => _service.CreateBooking(Request(2, 2)));

        Assert.Equal(5, TestDatabase.Count("SELECT COUNT(*) FROM booking"));
    }


    [Fact]
    public void PayBooking_CorrectVersion_SetsPaidAndIncrementsVersion()
    {
        BookingDetails booking = _service.PayBooking(5, 1);

        Assert.Equal("paid", booking.Status);
        Assert.Equal(2, booking.Version);
    }

    [Fact]
    public void PayBooking_WrongVersion_ThrowsConflictAndChangesNothing()
    {
        Assert.Throws<BookingConflictException>(
            () => _service.PayBooking(5, 0));

        Assert.Equal(1, TestDatabase.Count(
            "SELECT COUNT(*) FROM booking WHERE booking_id = 5 AND status = 'created' AND version = 1"));
    }

    [Fact]
    public void PayBooking_AlreadyPaid_Throws()
    {
        var ex = Assert.Throws<BookingException>(
            () => _service.PayBooking(1, 1));

        Assert.Equal("Оплатити неможливо: бронювання має статус 'paid'", ex.Message);
    }

    [Fact]
    public void PayBooking_UnknownBooking_Throws()
    {
        var ex = Assert.Throws<BookingException>(
            () => _service.PayBooking(999, 1));

        Assert.Equal("Бронювання не знайдено", ex.Message);
    }


    [Fact]
    public void CancelBooking_Created_DeletesBookingAndItsTickets()
    {
        bool deleted = _service.CancelBooking(5);

        Assert.True(deleted);
        Assert.Null(_service.GetBooking(5));

        Assert.Equal(0, TestDatabase.Count("SELECT COUNT(*) FROM ticket WHERE booking_id = 5"));
        Assert.Equal(9, TestDatabase.Count("SELECT COUNT(*) FROM ticket"));
    }

    [Fact]
    public void CancelBooking_Paid_ThrowsAndKeepsBooking()
    {
        var ex = Assert.Throws<BookingException>(
            () => _service.CancelBooking(1));

        Assert.Equal("Оплачене бронювання скасувати неможливо", ex.Message);

        BookingDetails? booking = _service.GetBooking(1);
        Assert.NotNull(booking);
        Assert.Equal(2, booking.Tickets.Count);
    }

    [Fact]
    public void CancelBooking_UnknownBooking_ReturnsFalse()
    {
        bool deleted = _service.CancelBooking(999);

        Assert.False(deleted);
    }


    [Fact]
    public void GetBooking_ReturnsTicketsAndTotalPrice()
    {
        BookingDetails? booking = _service.GetBooking(1);

        Assert.NotNull(booking);
        Assert.Equal("paid", booking.Status);
        Assert.Equal(2, booking.Tickets.Count);
        Assert.Equal(300m, booking.TotalPrice);
    }
}