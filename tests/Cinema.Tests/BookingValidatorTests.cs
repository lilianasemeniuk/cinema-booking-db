using Cinema.Api.Services;

namespace Cinema.Tests;

public class BookingValidatorTests
{
    [Fact]
    public void EmptyList_Throws()
    {
        var ex = Assert.Throws<BookingException>(
            () => BookingValidator.ValidateSeatIds(new List<int>()));

        Assert.Equal("Оберіть хоча б одне місце", ex.Message);
    }

    [Fact]
    public void NullList_Throws()
    {
        Assert.Throws<BookingException>(
            () => BookingValidator.ValidateSeatIds(null));
    }

    [Fact]
    public void MoreThanTenSeats_Throws()
    {
        List<int> seats = Enumerable.Range(1, 11).ToList();

        Assert.Throws<BookingException>(
            () => BookingValidator.ValidateSeatIds(seats));
    }

    [Fact]
    public void DuplicateSeats_Throws()
    {
        var ex = Assert.Throws<BookingException>(
            () => BookingValidator.ValidateSeatIds(new List<int> { 3, 3 }));

        Assert.Equal("Місця в бронюванні не повинні повторюватися", ex.Message);
    }

    [Fact]
    public void ExactlyTenSeats_DoesNotThrow()
    {
        List<int> seats = Enumerable.Range(1, 10).ToList();

        var ex = Record.Exception(() => BookingValidator.ValidateSeatIds(seats));

        Assert.Null(ex);
    }

    [Fact]
    public void ValidSeats_DoesNotThrow()
    {
        var ex = Record.Exception(
            () => BookingValidator.ValidateSeatIds(new List<int> { 1, 2, 3 }));

        Assert.Null(ex);
    }
}