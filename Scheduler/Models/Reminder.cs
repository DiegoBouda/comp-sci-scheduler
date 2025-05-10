using System;
using System.Timers;
namespace Scheduler.Models
{
    public class Reminder
    {
        public int ReminderId { get; set; } 
        public DateTime NotifyTime { get; set; }
        public string Message { get; set; }
        private System.Timers.Timer? _timer; 

        public Event Event {get;set;}
        public int EventId { get; set; }

        public int UserId { get; set; } // User ID Foreign Key
        public User User { get; set; } // Navigation property for User

        public Reminder(DateTime notifyTime, string message, Event evt)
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
            Message = message;
            NotifyTime = notifyTime;
            Event = evt;
        }
        public Reminder() {}

        public void SendReminder() { 
            Console.WriteLine($"🔔 Reminder: {Message} (Event ID: {Event.Title}) at {NotifyTime}");
        } 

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
