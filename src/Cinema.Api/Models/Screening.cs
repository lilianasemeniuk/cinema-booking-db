namespace Cinema.Api.Models;

public class Screening
{
    public int ScreeningId { get; set; }
    public int MovieId { get; set; }
    public int HallId { get; set; }
    public DateTime StartTime { get; set; }
    public decimal BasePrice { get; set; }
}