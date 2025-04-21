using System;
using System.Collections.Generic;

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
        public Staff Staff { get; set; } // Navigation to Staff account
        public Client Client { get; set; } // Navigation to Client account

        public int EventId { get; set; } // Foreign key to Event
        public int StaffId { get; set; } // Foreign key to Staff

        public abstract void ViewEvents(); 
        public abstract void UpdateUser();

        public EventService EventService{ get; set; }
        public abstract void RegisterForEvent(Event ev);
        public List<CheckIn> GetCheckInsForMonth(DateTime month)
        {
            return CheckIns.Where(ci => ci.CheckInTime.Month == month.Month && ci.CheckInTime.Year == month.Year).ToList();
        }

        public void AddCheckIn(CheckIn checkIn)
        {
            CheckIns.Add(checkIn);
        }
        public void RemoveCheckIn(CheckIn checkIn)
        {
            CheckIns.Remove(checkIn);
        }
        public void DeleteUser()
        {
            _userService.DeleteUser(UserId);
        }
        public bool IsAvailable(DateTime start, DateTime end)
        {
            return !ReservedTimeSlots.Any(slot => slot.ConflictsWith(new TimeSlot(start, end)));
        }

        public void ReserveTimeSlot(TimeSlot slot)
        {
            ReservedTimeSlots.Add(slot);
        }

        public bool IsEligibleForEvents()
        {
            var eventService = new EventService();
            int checkInsThisMonth = eventService.GetTotalCheckInDays(UserId, DateTime.Now);
            return checkInsThisMonth < 5 || DateJoined.AddMonths(6) <= DateTime.Now;
        }
    }
}
