using Application.DTOs.Bookings;

namespace Application.Exceptions;

public class BookingConflictException : Exception
{
    public IReadOnlyCollection<ConflictingBookingResponse> Conflicts { get; }

    public BookingConflictException(
        IReadOnlyCollection<ConflictingBookingResponse> conflicts)
        : base("Requested time slot conflicts with an existing booking.")
    {
        Conflicts = conflicts;
    }
}