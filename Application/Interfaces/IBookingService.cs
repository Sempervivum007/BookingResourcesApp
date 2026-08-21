using Application.DTOs.Bookings;

namespace Application.Interfaces
{
    public interface IBookingService
    {
        Task<BookingResponse> CreateAsync(CreateBookingRequest request,
            CancellationToken cancellationToken);

        Task<IReadOnlyCollection<BookingResponse>> GetAllAsync(
            Guid? resourceId, DateTime? date, string? status,
            CancellationToken cancellationToken);

        Task<BookingResponse?> GetByIdAsync(Guid id,CancellationToken cancellationToken);

        Task<bool> CancelAsync(Guid id,CancellationToken cancellationToken);

        Task<BookingResponse> RescheduleAsync(Guid id, RescheduleBookingRequest request,
            CancellationToken cancellationToken);
    }
}