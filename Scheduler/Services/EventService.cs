using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Scheduler.Data;
using Scheduler.Models;
using Scheduler.Views;
using System.Diagnostics;
namespace Scheduler.Services
{
    public class EventService
    {
        public EventService(){

        }


        // Methods
        public static List<Event> GetAllEvents(SchedulerContext context) { 
            return context.Events
                .Include(e => e.Room)
                .Include(e => e.CheckIns)
                .ToList();
        }
        public static void CreateEvent(string title, DateTime startTime, DateTime endTime, Room location, EventCategory category, Department department, SchedulerContext context, Staff organizer) 
        {
            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentException("Title is required");
            }

            if (location == null)
            {
                throw new ArgumentException("Location is required");
            }

            if (organizer == null)
            {
                throw new ArgumentException("Organizer is required");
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

            var startTimeUtc = startTime.Kind == DateTimeKind.Unspecified 
                ? DateTime.SpecifyKind(startTime, DateTimeKind.Local).ToUniversalTime()
                : startTime.ToUniversalTime();
                
            var endTimeUtc = endTime.Kind == DateTimeKind.Unspecified 
                ? DateTime.SpecifyKind(endTime, DateTimeKind.Local).ToUniversalTime()
                : endTime.ToUniversalTime();

            var evt = new Event
            {
                Title = title,
                StartTime = startTimeUtc,  // Use UTC time
                EndTime = endTimeUtc,      // Use UTC time
                Room = location,
                RoomId = location.RoomId,
                Category = category,
                Department = department,
                Organizer = organizer,
                OrganizerId = organizer.UserId,
                MaxCapacity = location.Capacity
            };
            context.Events.Add(evt);
            context.SaveChanges();
        }

        public static void UpdateEvent(Event evt, string title, DateTime startTime, DateTime endTime, Room location, EventCategory category, Department? department, SchedulerContext context)
        {
            if (evt == null)
                throw new ArgumentNullException(nameof(evt), "Event cannot be null");

            if (string.IsNullOrEmpty(title))
                throw new ArgumentException("Title is required");

            if (location == null)
                throw new ArgumentException("Location is required");

            // Convert to UTC if the times are in local time
            var startTimeUtc = startTime.Kind == DateTimeKind.Unspecified 
                ? DateTime.SpecifyKind(startTime, DateTimeKind.Local).ToUniversalTime()
                : startTime.ToUniversalTime();
                
            var endTimeUtc = endTime.Kind == DateTimeKind.Unspecified 
                ? DateTime.SpecifyKind(endTime, DateTimeKind.Local).ToUniversalTime()
                : endTime.ToUniversalTime();

            if (startTimeUtc >= endTimeUtc)
                throw new ArgumentException("End time must be after start time");

            var originalStartTime = evt.StartTime;

            evt.Title = title;
            evt.StartTime = startTimeUtc;
            evt.EndTime = endTimeUtc;
            evt.Room = location;
            evt.RoomId = location.RoomId;
            evt.Category = category;
            evt.Department = department;

            if (originalStartTime != startTimeUtc)
            {
                ReminderService.UpdateReminder(evt, context, MainWindow.NotificationService);
            }

            context.SaveChanges();
        }
        public static void DeleteEvent(int eventId, SchedulerContext context)
        {
            var evt = context.Events.Find(eventId);
            if (evt == null)
                throw new ArgumentException($"Event with ID {eventId} not found");

            context.Events.Remove(evt);
            context.SaveChanges(); 
        }
        public static List<Event> FilterEventsByCategory(EventCategory category, SchedulerContext context)
        {
            return context.Events
                .Where(e => e.Category == category)
                .Include(e => e.Room)
                .ToList();
        }
        
        public static List<Event> RecommendEvents(int userId, SchedulerContext context)
        {
            return context.Events
                .Include(e => e.CheckIns)
                .Where(e => !e.IsFull())
                .Take(5)
                .ToList();
        }

        public static int GetTotalCheckInDays(int userId, DateTime month, SchedulerContext context)
        {
            return context.CheckIns
                .Where(c => c.UserId == userId && 
                            c.CheckInTime.Month == month.Month && 
                            c.CheckInTime.Year == month.Year)
                .Select(c => c.CheckInTime.Date)
                .Distinct()
                .Count();
        }


        public static Event? GetEventById(int eventId, SchedulerContext context)
        {
            return context.Events
                .Include(e => e.Room)
                .Include(e => e.CheckIns)
                .FirstOrDefault(e => e.EventId == eventId);
        }

        public static int GetTotalCheckInForEvent(int eventId, SchedulerContext context)
        {
            return context.CheckIns.Count(c => c.EventId == eventId);
        }
    }
}
