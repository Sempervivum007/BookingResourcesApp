using BookingResourcesApp.Domain.Enums;

namespace Application.DTOs.Bookings
{
    public sealed record BookingResponse(
            Guid Id,
            Guid ResourceId,
            string UserName,
            DateTime StartTime,
            DateTime EndTime,
            BookingStatus Status,
            int Priority,
            DateTime CreatedAt,
            DateTime UpdatedAt
        );
}