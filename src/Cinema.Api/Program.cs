using Cinema.Api.Repositories;
using Cinema.Api.Models;
using Cinema.Api.Services;

var builder = WebApplication.CreateBuilder(args);

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<MovieRepository>();
builder.Services.AddScoped<ScreeningRepository>();
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<ReportRepository>();
builder.Services.AddScoped<BookingRepository>();

builder.Services.AddScoped<BookingService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => "Cinema API працює");

app.MapGet("/movies", (MovieRepository repository) => repository.GetAll());

app.MapGet("/movies/{movieId}/screenings",
    (int movieId, int? page, int? pageSize, ScreeningRepository repository) =>
        repository.GetByMovie(movieId, page ?? 1, pageSize ?? 10));

app.MapGet("/customers",
    (string? name, int? page, int? pageSize, CustomerRepository repository) =>
        repository.Search(name ?? "", page ?? 1, pageSize ?? 10));

app.MapGet("/reports/movies", (ReportRepository repository) => repository.GetMovieStats());

app.MapGet("/bookings/{bookingId}", (int bookingId, BookingService service) =>
{
    BookingDetails? booking = service.GetBooking(bookingId);
    return booking == null
        ? Results.NotFound(new { error = "Бронювання не знайдено" })
        : Results.Ok(booking);
});

app.MapPost("/bookings", (CreateBookingRequest request, BookingService service) =>
{
    try
    {
        BookingDetails booking = service.CreateBooking(request);
        return Results.Created($"/bookings/{booking.BookingId}", booking);
    }
    catch (BookingException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPut("/bookings/{bookingId}/pay",
    (int bookingId, PayBookingRequest request, BookingService service) =>
{
    try
    {
        BookingDetails booking = service.PayBooking(bookingId, request.Version);
        return Results.Ok(booking);
    }
    catch (BookingConflictException ex)
    {
        return Results.Conflict(new { error = ex.Message });
    }
    catch (BookingException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapDelete("/bookings/{bookingId}", (int bookingId, BookingService service) =>
{
    try
    {
        bool deleted = service.CancelBooking(bookingId);
        return deleted
            ? Results.NoContent()
            : Results.NotFound(new { error = "Бронювання не знайдено" });
    }
    catch (BookingConflictException ex)
    {
        return Results.Conflict(new { error = ex.Message });
    }
    catch (BookingException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapDelete("/customers/{customerId}", (int customerId, CustomerRepository repository) =>
{
    bool deleted = repository.SoftDelete(customerId);
    return deleted
        ? Results.NoContent()
        : Results.NotFound(new { error = "Клієнта не знайдено або його вже видалено" });
});

app.Run();