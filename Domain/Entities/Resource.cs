namespace BookingResourcesApp.Domain.Entities
{
    public class Resource
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!;
        public int Capacity { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Booking> Bookings { get; set; } = [];

        private Resource()
        {
        }

        public Resource(string name, string type, int capacity)
        {
            Id = Guid.NewGuid();
            Name = name;
            Type = type;
            Capacity = capacity;
            IsActive = true;
        }

        public void Update(string name, string type, int capacity, bool isActive)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.");

            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Type is required.");

            if (capacity <= 0)
                throw new ArgumentException(
                    "Capacity must be greater than zero.");

            Name = name;
            Type = type;
            Capacity = capacity;
            IsActive = isActive;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}