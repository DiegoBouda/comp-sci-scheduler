using System;
using System.Collections.Generic;

namespace Scheduler
{
    public class Event
    {
        public int EventId { get; set; } 
        public string? Title { get; set; } 
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Location { get; set; } // to be set to Room
        public string? Category { get; set; } // Change to Enum ?
        public string? Department { get; set; }
        public int MaxCapacity { get; set; } = 50; // should be set by event creator
        public int CurrentRegistrations { get; set; }
        public List<Reminder> Reminders { get; set; }
        public List<CheckIn> CheckIns { get; set; }


        public Event()
        {
            Reminders = new List<Reminder>();
            CheckIns = new List<CheckIn>();
        }

        public Event(int eventId, string title, DateTime startTime, DateTime endTime, string location, string category, string department)
        {
            if (eventId <= 0)
                throw new ArgumentException("Event ID must be positive", nameof(eventId));
            
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty", nameof(title));
            
            if (startTime >= endTime)
                throw new ArgumentException("Start time must be before end time", nameof(startTime));
            
            if (string.IsNullOrWhiteSpace(location))
                throw new ArgumentException("Location cannot be empty", nameof(location));
            
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Category cannot be empty", nameof(category));
            
            if (string.IsNullOrWhiteSpace(department))
                throw new ArgumentException("Department cannot be empty", nameof(department));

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
        
    
        public void AddReminder(string message, DateTime reminderTime) 
        {
            var reminder = new Reminder(Reminders.Count + 1, reminderTime, message, this);
            Reminders.Add(reminder);
        }
        public void RemoveReminder(Reminder reminder) 
        { 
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
            return CheckIns.Count >= MaxCapacity;
        }

        public bool IsOverlapping(DateTime startTime, DateTime endTime)
        {
            return (startTime >= StartTime && startTime < EndTime) ||
                   (endTime > StartTime && endTime <= EndTime) ||
                   (startTime <= StartTime && endTime >= EndTime);
        }
    }
}
