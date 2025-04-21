namespace Scheduler{

    public abstract class Room : IResourceAvailability
    {
        public int RoomId { get; set; }
        public string Name { get; set; }
        public List<TimeSlot> ReservedTimeSlots { get; set; } = new List<TimeSlot>();
        public List<Event> Events { get; set; } = new();
        public Event Event { get; set; } // Navigation to current Event
        public int? EventId { get; set; }

        public Room(int roomId, string name)
        {
            RoomId = roomId;
            Name = name;
        }

        public Room() {}

        public virtual void Reserve()
        {
            Console.WriteLine($"Room {Name} has been successfully reserved.");
        }

        public bool IsAvailable(DateTime start, DateTime end)
        {
            return !ReservedTimeSlots.Any(slot => slot.ConflictsWith(new TimeSlot(start, end)));
        }

        public void ReserveTimeSlot(TimeSlot slot)
        {
            ReservedTimeSlots.Add(slot);
        }
    }
}