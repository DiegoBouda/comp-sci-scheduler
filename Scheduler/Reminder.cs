using System;
using System.Timers;
namespace Scheduler
{
    public class Reminder
    {
        public int ReminderId { get; set; } 
        public DateTime NotifyTime { get; set; } // Time to notify for the reminder
        public string Message { get; set; } // Reminder message
        private System.Timers.Timer? _timer; //timer to trigger reminder
        public Event Event {
            get;set; //linked to an event 
        }
        public int UserId { get; set; } // User ID
        public User User { get; set; } // Navigation property for User

        public Reminder(int reminderId, DateTime notifyTime, string message, Event evt)
        {
            if (notifyTime <= DateTime.Now)
            {
                throw new ArgumentException("Reminder time must be in the future", nameof(NotifyTime));
            }
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException("Reminder message cannot be empty.", nameof(message));
            }
            if (evt == null)
            {
                throw new ArgumentNullException(nameof(evt), "Reminder must be linked to a valid event.");
            }
            

            ReminderId = reminderId;
            Message = message;
            NotifyTime = notifyTime;
            Event = evt;
        }
        public Reminder() {}
        public void SendReminder() { 
            Console.WriteLine($"🔔 Reminder: {Message} (Event ID: {Event.Title}) at {NotifyTime}");
        } // Sends a reminder
        public bool IsReminderDue() { return DateTime.Now >= NotifyTime ;} // Check if it is time to send reminder
        public void StartReminder()
        {
            double timeToReminder = (NotifyTime - DateTime.Now).TotalMilliseconds;
            if (timeToReminder > 0)
            {
                _timer = new System.Timers.Timer(timeToReminder);
                _timer.Elapsed += OnTimedEvent;
                _timer.AutoReset = false;
                _timer.Start();
            }
            else
            {
                SendReminder();
            }
        }
        private void OnTimedEvent(object? sender, ElapsedEventArgs e)
        {
            SendReminder();
            _timer.Stop();
        }
        public void CancelReminder()
        {
            _timer?.Stop();
            _timer?.Dispose();
        }

    }

}
