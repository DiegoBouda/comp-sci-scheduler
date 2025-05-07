using System;
using System.Collections.Generic;

namespace Scheduler.Models
{
    public class CheckIn
    {
        public int CheckInId { get; set; }
        public DateTime CheckInTime { get; set; }


        public Event Event { get; set; } // Reference to the associated event
        public int EventId { get; set; } // Event

        public User User { get; set; } // Navigation property for User
        public int UserId { get; set; } // User 
        public Staff? Staff { get; set; } // Navigation to Staff who manages the event
        public Client? Client { get; set; } // Navigation to Client who attends the event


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
        }
        

        public CheckIn() {}

        
        public bool IsCheckInValid()
        {
            return Event != null && CheckInTime >= Event.StartTime && CheckInTime <= Event.EndTime && !Event.IsFull();
        }


        public override string ToString()
        {
            return $"CheckIn ID: {CheckInId}, User: {UserId}, Event: {EventId}, Time: {CheckInTime}";
        }
    }
}
