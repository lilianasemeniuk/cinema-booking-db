namespace Cinema.Api.Models;

public class TicketInfo
{
    public int TicketId { get; set; }
    public int ScreeningId { get; set; }
    public int SeatId { get; set; }
    public int NumRow { get; set; }
    public int NumSeat { get; set; }
    public string SeatType { get; set; } = "";
    public decimal Price { get; set; }
}