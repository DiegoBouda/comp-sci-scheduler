using System;

namespace Scheduler
{
    public class Reminder
    {
        // Properties
        public int ReminderId { get; set; } 
        public DateTime NotifyTime { get; set; } // Time to notify for the reminder
        public string Message { get; set; } // Reminder message

        // Methods
        public void SendReminder() { } // Sends a reminder
        public bool IsReminderDue() { return true ;} // Check if it is time to send reminder
    }
}
