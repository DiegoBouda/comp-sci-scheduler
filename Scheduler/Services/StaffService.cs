using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Scheduler.Data;
using Scheduler.Models;
namespace Scheduler.Services
{
    public class StaffService
    {
        public StaffService(){}

        public void AssignManagedEvent(Staff staff, Event managedEvent, SchedulerContext context)
        {
            if (staff == null) throw new ArgumentNullException(nameof(staff));
            if (managedEvent == null) throw new ArgumentNullException(nameof(managedEvent));

            staff.ManagedEvents.Add(managedEvent);
            context.Users.Update(staff);
            context.SaveChanges();
        }
        public static void UpdateEvent(Staff staff, int eventId, string title, Room room, EventCategory category, DateTime startTime, DateTime endTime, SchedulerContext context)
        {
            var evt = EventService.GetEventById(eventId, context);
            if (evt == null)
                throw new ArgumentException($"Event with ID {eventId} not found");

            EventService.UpdateEvent(evt, title, startTime, endTime, room, category, staff.Department, context);
        }

        public static void DeleteEvent(Staff staff, int eventId, SchedulerContext context)
        {
            var evt = EventService.GetEventById(eventId, context);
            if (evt == null)
                throw new ArgumentException($"Event with ID {eventId} not found");

            EventService.DeleteEvent(eventId, context);
            staff.ManagedEvents.RemoveAll(e => e.EventId == eventId);
        }
        public static void ShowManagedEvents(Staff staff, SchedulerContext context)
        {
            var managedEvents = context.Events
                .Include(e => e.Room)
                .Where(e => e.OrganizerId == staff.UserId)
                .ToList();

            if (!managedEvents.Any())
            {
                Console.WriteLine("\nYou are not currently managing any events.");
                return;
            }

            Console.WriteLine("\nManaged Events:");
            foreach (var e in managedEvents)
            {
                Console.WriteLine(e);
            }
        }
    }
}