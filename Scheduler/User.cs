using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Scheduler
{
    public abstract class User : IResourceAvailability
    {
        public int UserId { get; set; } 
        public string UserName { get; set; }
        public string Name { get; set; } 
        public string Email { get; set; } 
        public string Role { get; set; } //Client or Staff
        public DateTime DateJoined { get; set; } //When the user joined
        public List<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
        public List<Reminder> Reminders { get; set; } = new List<Reminder>();
        private static UserService _userService = new UserService();

        public List<TimeSlot> ReservedTimeSlots { get; set; } = new List<TimeSlot>();

        // Navigation properties

        public int EventId { get; set; } // Foreign key to Event
        public int StaffId { get; set; } // Foreign key to Staff

        public int AccountId { get; set; } // Foreign key to Account
        public abstract void ViewEvents(); 
        public abstract void UpdateUser();

        [NotMapped]
        public EventService EventService{ get; set; }
        public abstract void RegisterForEvent(Event ev);
        public List<CheckIn> GetCheckInsForMonth(DateTime month)
        {
            return CheckIns.Where(ci => ci.CheckInTime.Month == month.Month && ci.CheckInTime.Year == month.Year).ToList();
        }

        public void AddCheckIn(Event evt)
        {
            var checkIn = new CheckIn(CheckIns.Count + 1, this, evt);
            CheckIns.Add(checkIn);
            ReserveTimeSlot(new TimeSlot(evt.StartTime, evt.EndTime));
        }
        public void RemoveCheckIn(CheckIn checkIn)
        {
            CheckIns.Remove(checkIn);
        }
        public void DeleteUser()
        {
            _userService.DeleteUser(this);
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
