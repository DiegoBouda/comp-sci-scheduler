using System;
using System.Collections.Generic;
using System.Linq;

namespace Scheduler
{
    public class Staff : User
    {
        public string Department { get; set; }
        public List<Event> ManagedEvents { get; set; }
        private readonly EventService _eventService;

        public Staff(int userId, string userName, string name, string email, DateTime dateJoined, string department)
        {
            //Constructor Validation
            if (string.IsNullOrEmpty(userName))
            {
                throw new ArgumentNullException(nameof(userName));
            }
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("Email cannot be empty", nameof(email));
            }
            if (string.IsNullOrEmpty(department))
            {
                throw new ArgumentException("Email cannot be empty", nameof(department));
            }
            if (dateJoined > DateTime.Now)
            {
                throw new ArgumentException("Join date cannot be in the future", nameof(dateJoined));
            }
            
            UserId = userId;
            UserName = userName;
            Name = name;
            Email = email;
            DateJoined = dateJoined;
            Role = "Staff";
            Department = department;
            ManagedEvents = new List<Event>();
            CheckIns = new List<CheckIn>();
            _eventService = new EventService();
        }
                

        public override void ViewEvents()
        {
            var events = _eventService.GetAllEvents();

            if (events == null || !events.Any())
            {
                Console.WriteLine("\nNo events found.");
                return;
            }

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
            var evt = _eventService.GetEventById(eventId);

            if (evt == null)
            {
                throw new ArgumentException($"Event with ID {eventId} not found");
            }

            switch (action.ToLower())
            {
                case "update":
                    Console.WriteLine("Enter new title (press Enter to keep current): ");
                    string title = Console.ReadLine();
                    if (string.IsNullOrEmpty(title)) 
                    {
                        throw new ArgumentException("Title cannot be empty");
                    }

                    Console.WriteLine("Enter new location (press Enter to keep current): ");
                    string location = Console.ReadLine();
                    if (string.IsNullOrEmpty(location)) 
                        location = evt.Location;

                    Console.WriteLine("Enter new category (press Enter to keep current): ");
                    string category = Console.ReadLine();
                    if (string.IsNullOrEmpty(category)) 
                        category = evt.Category;

                    Console.WriteLine("Enter new start time (MM/dd/yyyy HH:mm) or press Enter to keep current: ");
                    DateTime startTime = evt.StartTime;
                    string startTimeInput = Console.ReadLine() ?? "";
                    if (!string.IsNullOrEmpty(startTimeInput))
                    {
                        if (!DateTime.TryParse(startTimeInput, out startTime))
                        {
                            throw new ArgumentException("Invalid start time format");
                        }
                        
                        // Add validation for past dates
                        if (startTime < DateTime.Now)
                        {
                            throw new ArgumentException("Start time cannot be in the past");
                        }
                    }

                    Console.WriteLine("Enter new end time (MM/dd/yyyy HH:mm) or press Enter to keep current: ");
                    DateTime endTime = evt.EndTime;
                    string endTimeInput = Console.ReadLine() ?? "";
                    if (!string.IsNullOrEmpty(endTimeInput))
                    {
                        if (!DateTime.TryParse(endTimeInput, out endTime))
                        {
                            throw new ArgumentException("Invalid end time format");
                        }
                        
                        // Add validation for end time before start time
                        if (endTime <= startTime)
                        {
                            throw new ArgumentException("End time must be after start time");
                        }
                    }

                    _eventService.UpdateEvent(evt, title, startTime, endTime, location, category, Department);
                    Console.WriteLine($"Successfully updated event: {evt.Title}");
                    break;

                case "delete":
                    _eventService.DeleteEvent(evt.EventId);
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
            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentException("Event title cannot be empty");
            }

            Console.WriteLine("Enter event location: ");
            string location = Console.ReadLine();
            if (string.IsNullOrEmpty(location))
            {
                throw new ArgumentException("Event location cannot be empty");
            }

            Console.WriteLine("Enter event category: ");
            string category = Console.ReadLine();
            if (string.IsNullOrEmpty(category))
            {
                throw new ArgumentException("Event category cannot be empty");
            }

            Console.WriteLine("Enter department: ");
            string department = Console.ReadLine();
            if (string.IsNullOrEmpty(department))
            {
                throw new ArgumentException("Event department cannot be empty");
            }

            Console.WriteLine("Enter start time (MM/dd/yyyy HH:mm): ");
            DateTime startTime;
            if (!DateTime.TryParse(Console.ReadLine(), out startTime))
            {
                throw new ArgumentException("Invalid start time format");
            }
            
            if (startTime < DateTime.Now)
            {
                throw new ArgumentException("Start time cannot be in the past");
            }

            Console.WriteLine("Enter end time (MM/dd/yyyy HH:mm): ");
            DateTime endTime;
            if (!DateTime.TryParse(Console.ReadLine(), out endTime))
            {
                throw new ArgumentException("Invalid end time format");
            }
            
            if (endTime <= startTime)
            {
                throw new ArgumentException("End time must be after start time");
            }

            _eventService.CreateEvent(_eventService.GetAllEvents().Count + 1, title, startTime, endTime, location, category, department);
            Console.WriteLine($"Event '{title}' created successfully. Event ID: {_eventService.GetAllEvents().Count}");
            ManagedEvents.Add(_eventService.GetAllEvents().Last());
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
