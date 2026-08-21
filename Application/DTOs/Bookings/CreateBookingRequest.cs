namespace Application.DTOs.Bookings
{
    public sealed record CreateBookingRequest(
            Guid ResourceId,
            string UserName,
            DateTime StartTime,
            DateTime EndTime,
            int Priority = 0
        );
}