using Cinema.Api.Repositories;
using Microsoft.Extensions.Configuration;

namespace Cinema.Tests;

public class QueryTests
{
    private readonly IConfiguration _configuration;

    public QueryTests()
    {
        TestDatabase.Reset();
        _configuration = TestDatabase.CreateConfiguration();
    }

    [Fact]
    public void GetAllMovies_ReturnsFiveMovies()
    {
        var repository = new MovieRepository(_configuration);

        var movies = repository.GetAll();

        Assert.Equal(5, movies.Count);
        Assert.Equal("Дюна: Частина друга", movies[0].Title);
        Assert.Equal(166, movies[0].DurationMin);
    }

    [Fact]
    public void GetScreeningsByMovie_ReturnsSortedByStartTime()
    {
        var repository = new ScreeningRepository(_configuration);

        var screenings = repository.GetByMovie(1, 1, 10);

        Assert.Equal(2, screenings.Count);
        Assert.Equal("Зал 1", screenings[0].HallName);
        Assert.Equal(150m, screenings[0].BasePrice);
        Assert.True(screenings[0].StartTime < screenings[1].StartTime);
    }

    [Fact]
    public void GetScreeningsByMovie_Pagination_ReturnsRequestedPage()
    {
        var repository = new ScreeningRepository(_configuration);

        var firstPage = repository.GetByMovie(1, 1, 1);
        var secondPage = repository.GetByMovie(1, 2, 1);

        Assert.Single(firstPage);
        Assert.Single(secondPage);
        Assert.Equal("Зал 1", firstPage[0].HallName);
        Assert.Equal("VIP Зал", secondPage[0].HallName);
    }

    [Fact]
    public void GetScreeningsByMovie_UnknownMovie_ReturnsEmptyList()
    {
        var repository = new ScreeningRepository(_configuration);

        var screenings = repository.GetByMovie(999, 1, 10);

        Assert.Empty(screenings);
    }

    [Fact]
    public void SearchCustomers_ExcludesSoftDeleted()
    {
        var repository = new CustomerRepository(_configuration);

        var customers = repository.Search("", 1, 10);

        Assert.Equal(4, customers.Count);
        Assert.DoesNotContain(customers, c => c.FullName == "Марія Ткачук");
    }

    [Fact]
    public void SearchCustomers_ByNamePart_IgnoresCase()
    {
        var repository = new CustomerRepository(_configuration);

        var customers = repository.Search("коваль", 1, 10);

        var customer = Assert.Single(customers);
        Assert.Equal("Олена Коваль", customer.FullName);
    }

    [Fact]
    public void MovieStats_RanksMoviesByRevenue()
    {
        var repository = new ReportRepository(_configuration);

        var stats = repository.GetMovieStats();

        Assert.Equal(5, stats.Count);

        Assert.Equal("Дюна: Частина друга", stats[0].Title);
        Assert.Equal(950m, stats[0].Revenue);
        Assert.Equal(5, stats[0].TicketsSold);
        Assert.Equal(1, stats[0].RevenueRank);
    }

    [Fact]
    public void MovieStats_MovieWithoutPaidTickets_HasZeroRevenue()
    {
        var repository = new ReportRepository(_configuration);

        var stats = repository.GetMovieStats();

        var shrek = Assert.Single(stats, s => s.Title == "Шрек");
        Assert.Equal(0m, shrek.Revenue);
        Assert.Equal(0, shrek.TicketsSold);
        Assert.Equal(4, shrek.RevenueRank);
    }
}