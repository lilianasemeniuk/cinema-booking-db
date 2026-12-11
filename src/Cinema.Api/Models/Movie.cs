namespace Cinema.Api.Models;

public class Movie
{
    public int MovieId { get; set; }
    public string Title { get; set; } = "";
    public int DurationMin { get; set; }
    public string AgeRating { get; set; } = "";
}