namespace Cinema.Api.Services;

public class BookingConflictException : Exception
{
    public BookingConflictException(string message) : base(message)
    {
    }
}