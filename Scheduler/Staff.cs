using System;
using System.Collections.Generic;
using System.Linq;

namespace Scheduler
{
    public class Staff : User
    {
        public string Department { get; set; }
        public List<Event> ManagedEvents { get; set; } 

        public Staff(int userId, string name, string email, DateTime dateJoined, string department)
        {
            UserId = userId;
            Name = name;
            Email = email;
            DateJoined = dateJoined;
            Role = "Staff";
            Department = department;
            ManagedEvents = new List<Event>();
            CheckIns = new List<CheckIn>();
        }

        public override void ViewEvents()
        {
            var eventService = new EventService();
            List<Event> events;

            events = eventService.GetAllEvents();
            Console.WriteLine($"\nShowing all events (Department: {Department}):");

            foreach (var evt in events)
            {
                bool isManaged = ManagedEvents.Any(e => e.EventId == evt.EventId);
                string managedStatus = isManaged ? "[MANAGED BY YOU]" : "";

                Console.WriteLine($"Event ID: {evt.EventId} {managedStatus}");
                Console.WriteLine($"Title: {evt.Title}");
                Console.WriteLine($"Time: {evt.StartTime} - {evt.EndTime}");
                Console.WriteLine($"Location: {evt.Location}");
                Console.WriteLine($"Category: {evt.Category}");
                Console.WriteLine($"Department: {evt.Department}");
                Console.WriteLine($"Current Registrations: {evt.CurrentRegistrations}/{evt.MaxCapacity}");
                Console.WriteLine("------------------------");
            }
        }

        public override void RegisterForEvent(Event evt)
        {
            if (evt == null)
            {
                throw new ArgumentNullException(nameof(evt), "Event cannot be null");
            }

            var checkIn = new CheckIn
            {
                UserId = this.UserId,
                EventId = evt.EventId,
                CheckInTime = DateTime.Now,
                Status = "Staff Registration"
            };

            CheckIns.Add(checkIn);

            Console.WriteLine($"Staff member successfully registered for event: {evt.Title}");
            Console.WriteLine($"Registration time: {checkIn.CheckInTime}");
            
            if (ManagedEvents.Any(e => e.EventId == evt.EventId))
            {
                Console.WriteLine("Note: You are registered as the managing staff for this event.");
            }
        }

        public void ManageEvent(Event evt, string action)
        {
            var eventService = new EventService();

            if (action.ToLower() != "create" && !CanManageEvent(evt))
            {
                throw new UnauthorizedAccessException($"You don't have permission to {action} this event");
            }

            switch (action.ToLower())
            {
                case "create":
                    if (evt.Department != Department)
                    {
                        throw new UnauthorizedAccessException($"You can only create events for {Department} department");
                    }

                    var createdEvent = eventService.CreateEvent(
                        evt.Title,
                        evt.StartTime,
                        evt.EndTime,
                        evt.Location,
                        evt.Category
                    );

                    ManagedEvents.Add(createdEvent);
                    Console.WriteLine($"Successfully created event: {createdEvent.Title}");
                    break;

                case "update":
                    eventService.UpdateEvent(evt);
                    Console.WriteLine($"Successfully updated event: {evt.Title}");
                    break;

                case "delete":
                    eventService.DeleteEvent(evt.EventId);
                    ManagedEvents.RemoveAll(e => e.EventId == evt.EventId);
                    Console.WriteLine($"Successfully deleted event: {evt.Title}");
                    break;

                default:
                    throw new ArgumentException($"Invalid action: {action}. Valid actions are: create, update, delete");
            }
        }

        public bool CanManageEvent(Event evt)
        {
            return evt.Department == Department || ManagedEvents.Any(e => e.EventId == evt.EventId);
        }

        public List<Event> GetManagedEventsForDepartment()
        {
            return ManagedEvents.Where(e => e.Department == Department).ToList();
        }
    }
}
