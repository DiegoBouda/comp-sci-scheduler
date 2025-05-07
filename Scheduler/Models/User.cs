using System;
using System.Collections.Generic;
using System.Linq;
using Scheduler.Interfaces;

namespace Scheduler.Models
{
    public abstract class User : IResourceAvailability
    {
        public int UserId { get; set; } 
        public string? UserName { get; set; }
        public string? Name { get; set; } 
        public string? Email { get; set; } 
        public string? Role { get; set; } 
        public DateTime DateJoined { get; set; }

        public List<CheckIn> CheckIns { get; set; } = new();  // Navigation: Check-ins attended
        public List<Reminder> Reminders { get; set; } = new(); // Navigation: Reminders created

        public int AccountId { get; set; } // FK to Account

        public List<TimeSlot> ReservedTimeSlots { get; set; } = new(); // For availability


        public List<CheckIn> GetCheckInsForMonth(DateTime month)
        {
            return CheckIns.Where(ci => ci.CheckInTime.Month == month.Month && ci.CheckInTime.Year == month.Year).ToList();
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

