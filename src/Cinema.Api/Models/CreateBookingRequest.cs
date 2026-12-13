namespace Cinema.Api.Models;

public class CreateBookingRequest
{
    public int CustomerId { get; set; }
    public int ScreeningId { get; set; }
    public List<int> SeatIds { get; set; } = new();
}