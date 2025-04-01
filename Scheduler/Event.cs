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
        public string? Location { get; set; }
        public string? Category { get; set; }
        public string? Department { get; set; }
        public int MaxCapacity { get; set; } = 50;
        public int CurrentRegistrations => CheckIns.Count;
        public List<Reminder> Reminders { get; set; }
        public List<CheckIn> CheckIns { get; set; }
        public List<IResource> Resources { get; set; }

        public Event()
        {
            Reminders = new List<Reminder>();
            CheckIns = new List<CheckIn>();
            Resources = new List<IResource>();
        }

        public Event(int eventId, string title, DateTime startTime, DateTime endTime, string location, string category, string department)
        {
            EventId = eventId;
            Title = title;
            StartTime = startTime;
            EndTime = endTime;
            Location = location;
            Category = category;
            Department = department;
            Reminders = new List<Reminder>();
            CheckIns = new List<CheckIn>();
            Resources = new List<IResource>();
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
