namespace Application.DTOs.Bookings;

public sealed record RescheduleBookingRequest(
    DateTime StartTime,
    DateTime EndTime);