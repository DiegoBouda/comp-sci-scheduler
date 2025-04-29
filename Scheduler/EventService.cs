using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Scheduler
{
    public class EventService
    {
        private readonly SchedulerContext _context;

        public EventService(SchedulerContext context)
        {
            _context = context;
        }

        // Methods
        public List<Event> GetAllEvents() { 
            return _context.Events
                .Include(e => e.Room)
                .Include(e => e.CheckIns)
                .ToList(); }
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

            TimeSpan duration = endTime - startTime;
            
            if (duration < TimeSpan.FromMinutes(15))
            {
                throw new ArgumentException("Event duration must be at least 15 minutes.");
            }

            if (duration > TimeSpan.FromHours(12))
            {
                throw new ArgumentException("Event duration cannot exceed 12 hours.");
            }

            if (!Enum.IsDefined(typeof(EventCategory), category))
            {
                throw new ArgumentException($"{category} is not valid.");
            }
            
            if (!Enum.IsDefined(typeof(Department), department))
            {
                throw new ArgumentException($"{department} is not valid.");
            }



            var evt = new Event
            {
                Title = title,
                StartTime = startTime,
                EndTime = endTime,
                Room = location,
                RoomId = location.RoomId,
                Category = category,
                Department = department
            };
            _context.Events.Add(evt);
            _context.SaveChanges();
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
            evt.Room = location;
            evt.Category = category;
            evt.Department = department;
            _context.SaveChanges();
        }
        public void DeleteEvent(int eventId)
        {
            var evt = _context.Events.Find(eventId);
            if (evt == null)
                throw new ArgumentException($"Event with ID {eventId} not found");

            _context.Events.Remove(evt);
            _context.SaveChanges(); 
        }
        public List<Event> FilterEventsByCategory(EventCategory category)
        {
            return _context.Events
                .Where(e => e.Category == category)
                .Include(e => e.Room)
                .ToList();
        }
        
        public List<Event> RecommendEvents(int userId)
        {
            return _context.Events
                .Include(e => e.CheckIns)
                .Where(e => !e.IsFull())
                .Take(5)
                .ToList();
        }

        public int GetTotalCheckInDays(int userId, DateTime month)
        {
            return _context.CheckIns
                .Where(c => c.UserId == userId && 
                            c.CheckInTime.Month == month.Month && 
                            c.CheckInTime.Year == month.Year)
                .Select(c => c.CheckInTime.Date)
                .Distinct()
                .Count();
        }


        public Event? GetEventById(int eventId)
        {
            return _context.Events
                .Include(e => e.Room)
                .Include(e => e.CheckIns)
                .FirstOrDefault(e => e.EventId == eventId);
        }
    }
}
