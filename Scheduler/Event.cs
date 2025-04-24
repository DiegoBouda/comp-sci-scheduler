using System;
using System.Collections.Generic;

namespace Scheduler
{
    public enum EventCategory
    {
        Workshop,
        Seminar,
        Meeting,
        Training,
        Other
    }
    public enum Department
    {
        IT,
        Admission,
        Finance,
        General
    }
    public class Event
    {
        private const int DefaultMaxCapacity = 50;
        public int EventId { get; set; } 
        public string? Title { get; set; } 
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Room Location { get; set; } 
        public EventCategory Category { get; set; } 
        public Department Department { get; set; }
        public int MaxCapacity { get; set; }
        public int CurrentRegistrations { get; set; }
        public List<Reminder> Reminders { get; set; }
        public List<CheckIn> CheckIns { get; set; }
        public int RoomId { get; set; } // Foreign key

        private static int _nextReminderId = 1;

        public TimeSpan? DefaultReminderOffset { get; set; } = TimeSpan.FromMinutes(1); // Default reminder: 1 mins before

        public Event(int eventId, string title, DateTime startTime, DateTime endTime, Room location, EventCategory category, Department department)
        {
            if (eventId <= 0)
                throw new ArgumentException("Event ID must be positive", nameof(eventId));
            
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty", nameof(title));
            
            if (startTime >= endTime)
                throw new ArgumentException("Start time must be before end time", nameof(startTime));
            

            EventId = eventId;
            Title = title;
            StartTime = startTime;
            EndTime = endTime;
            Location = location;
            Category = category;
            Department = department;
            CurrentRegistrations = 0;
            MaxCapacity = 50;
            Reminders = new List<Reminder>();
            CheckIns = new List<CheckIn>();
        }
        public Event() {}
    
        public void AddReminder(string message, DateTime reminderTime) 
        {
            var reminder = new Reminder(_nextReminderId++, reminderTime, message, this);
            Reminders.Add(reminder);
            reminder.StartReminder();
        }
        public void RemoveReminder(Reminder reminder) 
        { 
            reminder.CancelReminder();
            Reminders.Remove(reminder);
        }
        public void AddCheckIn(CheckIn checkIn) 
        {
            CheckIns.Add(checkIn);
        }
        public void RemoveCheckIn(CheckIn checkIn) 
        {
            CheckIns.Remove(checkIn);
        }
        public List<Reminder> GetReminders() 
        { 
            return Reminders;
        }
        public List<CheckIn> GetCheckIns() 
        { 
            return CheckIns;
        }

        public bool IsFull()
        {
            var result = CheckIns.Count >= MaxCapacity;
            Console.WriteLine($"DEBUG: Event {Title} has {CheckIns.Count} check-ins, max capacity is {MaxCapacity}, IsFull = {result}");
            return result;
        }

        public bool IsOverlapping(DateTime startTime, DateTime endTime)
        {
            return (startTime >= StartTime && startTime < EndTime) ||
                   (endTime > StartTime && endTime <= EndTime) ||
                   (startTime <= StartTime && endTime >= EndTime);
        }
        public void SetupDefaultReminderForUser()
        {
            if (DefaultReminderOffset.HasValue)
            {
                var reminderTime = StartTime - DefaultReminderOffset.Value;
                if (reminderTime > DateTime.Now)
                {
                    var reminder = new Reminder(Reminders.Count + 1, reminderTime, $"Reminder: {Title} is starting soon!", this);
                    Reminders.Add(reminder);
                    reminder.StartReminder();
                }
            }
        }

    }

}
