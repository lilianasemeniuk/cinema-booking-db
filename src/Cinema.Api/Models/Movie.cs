namespace Cinema.Api.Models;

public class Movie
{
    public int MovieId { get; set; }
    public string Title { get; set; } = "";
    public int Duration { get; set; }
    public string AgeRating { get; set; } = "";
}