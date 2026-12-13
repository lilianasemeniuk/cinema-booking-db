namespace Cinema.Api.Models;

public class BookingDetails
{
    public int BookingId { get; set; }
    public int CustomerId { get; set; }
    public string Status { get; set; } = "";
    public int Version { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalPrice { get; set; }
    public List<TicketInfo> Tickets { get; set; } = new();
}