using System;
using System.Collections.Generic;

namespace Scheduler
{
    public class CheckIn
    {
        public int CheckInId { get; set; }
        public DateTime CheckInTime { get; set; }
        public int UserId { get; set; } // User 
        public int EventId { get; set; } // Event
        public string Status { get; set; }
        public Event Event { get; set; } // Reference to the associated event
        public User User { get; set; } // Navigation property for User
        public Staff Staff { get; set; } // Navigation to Staff who manages the event
        public Client Client { get; set; } // Navigation to Client who attends the event
        public List<Reminder> Reminders { get; set; } = new List<Reminder>(); // Collection of reminders for the event
        public int StaffUserId { get; set; } 
        public int ClientUserId { get; set; }
        
        public CheckIn(int checkInId, int userId, Event evt)
        {
            if (evt.IsFull())
            {
                throw new InvalidOperationException("Check-in failed: Event is full/");
            }
            DateTime now = DateTime.Now;
            if (now > evt.StartTime)
            {
                throw new InvalidOperationException("Check-in failed: Must be within event start and end time.");
            }
            CheckInId = checkInId;
            UserId = userId;
            EventId = evt.EventId;
            CheckInTime = now;
            Event = evt;
            Status = "Checked In";
            evt.AddCheckIn(this);
        }
        
        public CheckIn() {}
        public bool IsCheckInValid()
        {
            return Event != null && CheckInTime >= Event.StartTime && CheckInTime <= Event.EndTime && !Event.IsFull();
        }
        public override string ToString()
        {
            return $"CheckIn ID: {CheckInId}, User: {UserId}, Event: {EventId}, Time: {CheckInTime}, Status: {Status}";
        }
    }
}
