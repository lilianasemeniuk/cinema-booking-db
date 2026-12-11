namespace Cinema.Api.Models;

public class MovieStats
{
    public string Title { get; set; } = "";
    public int Screenings { get; set; }
    public int TicketsSold { get; set; }
    public decimal Revenue { get; set; }
    public decimal OccupancyPercent { get; set; }
    public int RevenueRank { get; set; }
}