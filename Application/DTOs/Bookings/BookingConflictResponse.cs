namespace Application.DTOs.Bookings
{
    public sealed record ConflictingBookingResponse(
            Guid BookingId,
            string UserName,
            DateTime StartTime,
            DateTime EndTime
        );

    public sealed record BookingConflictResponse(
            string Code,
            string Message,
            IReadOnlyCollection<ConflictingBookingResponse> Conflicts
        );
}