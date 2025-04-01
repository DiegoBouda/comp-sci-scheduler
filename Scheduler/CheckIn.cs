using System;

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

        public void MarkCheckIn() { /*mark user as checked in */ }
        public bool IsCheckInValid()
        {
            if (Event == null)
            {
                return false;
            }
            if (CheckInTime < Event.StartTime || CheckInTime > Event.EndTime)
            {
                return false;
            }
            if (Event.IsFull())
            {
                return false;
            }
            return true;
        }
    }
}
