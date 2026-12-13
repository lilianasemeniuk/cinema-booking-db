namespace Cinema.Api.Services;

public static class BookingValidator
{
    public const int MaxSeatsPerBooking = 10;

    public static void ValidateSeatIds(List<int>? seatIds)
    {
        if (seatIds == null || seatIds.Count == 0)
            throw new BookingException("Оберіть хоча б одне місце");

        if (seatIds.Count > MaxSeatsPerBooking)
            throw new BookingException($"Можна забронювати не більше {MaxSeatsPerBooking} місць");

        if (seatIds.Distinct().Count() != seatIds.Count)
            throw new BookingException("Місця в бронюванні не повинні повторюватися");
    }
}