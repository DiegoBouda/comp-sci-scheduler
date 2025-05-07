using System;
using System.Collections.Generic;
using System.Linq;
using Scheduler.Interfaces;
namespace Scheduler.Models{

    public abstract class Room : IResourceAvailability
    {
        public int RoomId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<TimeSlot> ReservedTimeSlots { get; set; } = new List<TimeSlot>();
        public List<Event> Events { get; set; } = new();

        public Room() {}

        public abstract void Reserve();


        public bool IsAvailable(DateTime start, DateTime end)
        {
            return !ReservedTimeSlots.Any(slot => slot.ConflictsWith(new TimeSlot(start, end)));
        }

        public void ReserveTimeSlot(TimeSlot slot)
        {
            ReservedTimeSlots.Add(slot);
        }

        public override string ToString()
        {
            return $"{Name} (ID: {RoomId})";
        }

    }
}