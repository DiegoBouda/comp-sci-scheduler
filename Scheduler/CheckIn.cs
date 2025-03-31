using System;

namespace Scheduler
{
    public class CheckIn
    {
        public int CheckInId { get; set; }
        public DateTime CheckInTime { get; set; }
        public int UserId { get; set; } // User 

        public void MarkCheckIn() { /*mark user as checked in */ }
        public bool IsCheckInValid() { /*See if checkin is valid*/}
    }
}
