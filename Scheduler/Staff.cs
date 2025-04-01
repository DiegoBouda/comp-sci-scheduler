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

        public void ManageEvent(string action, int eventId)
        {
            var eventService = new EventService();
            var evt = eventService.GetEventById(eventId);

            if (evt == null)
            {
                Console.WriteLine("Event not found!");
                return;
            }

            switch (action.ToLower())
            {
                case "update":
                    Console.WriteLine("Enter new title (press Enter to keep current): ");
                    string title = Console.ReadLine();
                    if (string.IsNullOrEmpty(title)) title = evt.Title;

                    Console.WriteLine("Enter new location (press Enter to keep current): ");
                    string location = Console.ReadLine();
                    if (string.IsNullOrEmpty(location)) location = evt.Location;

                    Console.WriteLine("Enter new category (press Enter to keep current): ");
                    string category = Console.ReadLine();
                    if (string.IsNullOrEmpty(category)) category = evt.Category;

                    Console.WriteLine("Enter department (press Enter to keep current): ");
                    string department = Console.ReadLine();
                    if (string.IsNullOrEmpty(department)) department = evt.Department;

                    eventService.UpdateEvent(evt, title, evt.StartTime, evt.EndTime, location, category, department);
                    Console.WriteLine($"Successfully updated event: {evt.Title}");
                    break;

                case "delete":
                    eventService.DeleteEvent(evt.EventId);
                    ManagedEvents.RemoveAll(e => e.EventId == evt.EventId);
                    Console.WriteLine($"Successfully deleted event: {evt.Title}");
                    break;

                default:
                    Console.WriteLine("Invalid action! Use 'update' or 'delete'.");
                    break;
            }
        }

        public void CreateNewEvent()
        {
            var eventService = new EventService();

            Console.WriteLine("Enter event title: ");
            string title = Console.ReadLine();

            Console.WriteLine("Enter event location: ");
            string location = Console.ReadLine();

            Console.WriteLine("Enter event category: ");
            string category = Console.ReadLine();

            Console.WriteLine("Enter department: ");
            string department = Console.ReadLine();

            Console.WriteLine("Enter start time (MM/dd/yyyy HH:mm): ");
            DateTime startTime;
            while (!DateTime.TryParse(Console.ReadLine(), out startTime))
            {
                Console.WriteLine("Invalid format. Please enter a valid date/time.");
            }

            Console.WriteLine("Enter end time (MM/dd/yyyy HH:mm): ");
            DateTime endTime;
            while (!DateTime.TryParse(Console.ReadLine(), out endTime) || endTime <= startTime)
            {
                Console.WriteLine("End time must be after start time.");
            }

            eventService.CreateEvent(title, startTime, endTime, location, category, department);
            Console.WriteLine($"Event '{title}' created successfully.");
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
