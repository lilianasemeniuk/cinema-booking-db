namespace Cinema.Api.Models;

public class ScreeningInfo
{
    public int ScreeningId { get; set; }
    public string Title { get; set; } = "";
    public string HallName { get; set; } = "";
    public DateTime StartTime { get; set; }
    public decimal BasePrice { get; set; }
}