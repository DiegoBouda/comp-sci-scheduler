using System;
using System.Collections.Generic;
using System.Linq;

namespace Scheduler
{
    public class EventService
    {
        public List<Event> Events { get; set; } // List of all events
        private int _nextEventId = 1; // Counter for generating unique event IDs

        public EventService()
        {
            Events = new List<Event>();
        }

        // Methods
        public List<Event> GetAllEvents() { return Events; }
        public void CreateEvent(string title, DateTime startTime, DateTime endTime, Room location, EventCategory category, Department department)
        {
            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentException("Title is required");
            }

            if (location == null)
            {
                throw new ArgumentException("Location is required");
            }

            if (startTime >= endTime)
            {
                throw new ArgumentException("End time must be after start time");
            }

            if (startTime < DateTime.Now)
            {
                throw new ArgumentException("Cannot create events in the past");
            }

            var evt = new Event(_nextEventId++, title, startTime, endTime, location, category, department);
            Events.Add(evt);
        }

        public void UpdateEvent(Event evt, string title, DateTime startTime, DateTime endTime, Room location, EventCategory category, Department department)
        {
            if (evt == null)
            {
                throw new ArgumentNullException(nameof(evt), "Event cannot be null");
            }

            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentException("Title is required");
            }

            if (location == null)
            {
                throw new ArgumentException("Location is required");
            }

            if (startTime >= endTime)
            {
                throw new ArgumentException("End time must be after start time");
            }

            evt.Title = title;
            evt.StartTime = startTime;
            evt.EndTime = endTime;
            evt.Location = location;
            evt.Category = category;
            evt.Department = department;
        }
        public void DeleteEvent(int eventId)
        {
            var evt = Events.FirstOrDefault(e => e.EventId == eventId);
            if (evt == null)
            {
                throw new ArgumentException($"Event with ID {eventId} not found");
            }
            Events.Remove(evt);
        }
        public List<Event> FilterEventsByCategory(EventCategory category)
        {
            return Events.Where(e => e.Category == category).ToList();
        }
        public List<Event> RecommendEvents(int userId) { return Events.Where(e => !e.IsFull()).Take(5).ToList(); }
        public int GetTotalCheckInDays(int userId, DateTime month) { return Events.SelectMany(e => e.CheckIns).Count(c => c.UserId == userId && c.CheckInTime.Month == month.Month && c.CheckInTime.Year == month.Year); }

        public Event? GetEventById(int eventId)
        {
            return Events.FirstOrDefault(e => e.EventId == eventId);
        }
        // public void AddReminderToEvent(int eventId, string message, DateTime reminderTime)
        // {
        //     var evt = GetEventById(eventId);
        //     if (evt != null)
        //     {
        //         evt.AddReminder(message, reminderTime);
        //     }
        //     else
        //     {
        //         throw new ArgumentException("Event not found");
        //     }
        // }

        // public void RemoveReminderFromEvent(int eventId, int reminderId)
        // {
        //     var evt = GetEventById(eventId);
        //     if (evt != null)
        //     {
        //         var reminder = evt.Reminders.FirstOrDefault(r => r.ReminderId == reminderId);
        //         if (reminder != null)
        //         {
        //             evt.RemoveReminder(reminder);
        //         }
        //         else
        //         {
        //             throw new ArgumentException("Reminder not found");
        //         }
        //     }
        //     else
        //     {
        //         throw new ArgumentException("Event not found");
        //     }
        // }
    }
}
