using BookingResourcesApp.Domain.Enums;

namespace BookingResourcesApp.Domain.Entities
{
    public class Booking
    {
        public Guid Id { get; set; }
        public Guid ResourceId { get; set; }
        public Resource Resource { get; set; } = null!;
        public string UserName { get; private set; } = null!;
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }
        public BookingStatus Status { get; private set; }
        public int Priority { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        private Booking()
        {
        }

        public Booking(Guid resourceId, string userName,
            DateTime startTime, DateTime endTime, int priority = 0)
        {
            if (endTime <= startTime)
                throw new ArgumentException(
                    "End time must be greater than start time");

            Id = Guid.NewGuid();
            ResourceId = resourceId;
            UserName = userName;
            StartTime = startTime;
            EndTime = endTime;
            Priority = priority;
            Status = BookingStatus.Confirmed;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            Status = BookingStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Reschedule(DateTime startTime, DateTime endTime)
        {
            if (endTime <= startTime)
                throw new ArgumentException(
                    "End time must be greater than start time.");

            StartTime = startTime;
            EndTime = endTime;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}