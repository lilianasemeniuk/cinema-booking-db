using Cinema.Api.Models;
using Cinema.Api.Repositories;
using Cinema.Api.Services;
using Microsoft.Extensions.Configuration;

namespace Cinema.Tests;

public class CustomerSoftDeleteTests
{
    private readonly IConfiguration _configuration;
    private readonly CustomerRepository _repository;

    public CustomerSoftDeleteTests()
    {
        TestDatabase.Reset();
        _configuration = TestDatabase.CreateConfiguration();
        _repository = new CustomerRepository(_configuration);
    }

    [Fact]
    public void SoftDelete_ActiveCustomer_HidesFromSearchButKeepsRow()
    {
        bool deleted = _repository.SoftDelete(4);

        Assert.True(deleted);

        Assert.Equal(3, _repository.Search("", 1, 10).Count);

        Assert.Equal(1, TestDatabase.Count(
            "SELECT COUNT(*) FROM customer WHERE customer_id = 4 AND deleted_at IS NOT NULL"));

        Assert.Equal(1, TestDatabase.Count(
            "SELECT COUNT(*) FROM booking WHERE customer_id = 4"));
    }

    [Fact]
    public void SoftDelete_Twice_SecondTimeReturnsFalse()
    {
        _repository.SoftDelete(4);

        bool deletedAgain = _repository.SoftDelete(4);

        Assert.False(deletedAgain);
    }

    [Fact]
    public void SoftDelete_UnknownCustomer_ReturnsFalse()
    {
        bool deleted = _repository.SoftDelete(999);

        Assert.False(deleted);
    }

    [Fact]
    public void SoftDeletedCustomer_CannotCreateBooking()
    {
        _repository.SoftDelete(2);
        var service = new BookingService(_configuration, new BookingRepository());

        var request = new CreateBookingRequest { CustomerId = 2, ScreeningId = 2, SeatIds = new List<int> { 1 } };

        Assert.Throws<BookingException>(() => service.CreateBooking(request));
    }
}