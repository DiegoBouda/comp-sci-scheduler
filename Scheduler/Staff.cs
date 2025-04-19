using System;
using System.Collections.Generic;
using System.Linq;

namespace Scheduler
{
    public class Staff : User
    {
        public string Department { get; set; }
        public List<Event> ManagedEvents { get; set; }
    

        public Staff(int userId, string userName, string name, string email, DateTime dateJoined, string department, EventService eventService)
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
            EventService = eventService;
        }
       
                

        public override void ViewEvents()
        {
            var events = EventService.GetAllEvents();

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
            var timeSlot = new TimeSlot(evt.StartTime, evt.EndTime);
            if (!IsAvailable(evt.StartTime, evt.EndTime))
            {
                Console.WriteLine("Staff is not available during the event time.");
                return;
            }
            try
            {
                var checkIn = new CheckIn(CheckIns.Count + 1, UserId, evt);
                CheckIns.Add(checkIn);
                ReserveTimeSlot(timeSlot);
                Console.WriteLine($"Staff member successfully registered for event: {evt.Title}");
                Console.WriteLine($"Registration time: {checkIn.CheckInTime}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Registration failed: {e.Message}");
            };
            
            
            if (ManagedEvents.Any(e => e.EventId == evt.EventId))
            {
                Console.WriteLine("Note: You are registered as the managing staff for this event.");
            }
        }

        public void ManageEvent(string action, int eventId)
        {
            var evt = EventService.GetEventById(eventId);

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
                    {
                        location = evt.Location;
                    }

                    Console.WriteLine("Enter new category (press Enter to keep current): ");
                    string category = Console.ReadLine();
                    if (string.IsNullOrEmpty(category)) 
                    {
                        category = evt.Category;
                    }
                    
                    Console.WriteLine("Enter new start time (MM/dd/yyyy HH:mm) or press Enter to keep current: ");
                    DateTime startTime = evt.StartTime;
                    DateTime endTime = evt.EndTime;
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

                        Console.WriteLine("Enter new end time (MM/dd/yyyy HH:mm) or press Enter to keep current: ");
                        string endTimeInput = Console.ReadLine() ?? "";
                        if (!string.IsNullOrEmpty(endTimeInput))
                        {
                            while (!DateTime.TryParse(endTimeInput, out endTime) || endTime <= startTime)
                            {
                                Console.WriteLine("End time must be after start time. Please enter a valid date/time or press Enter to keep current.");
                                endTimeInput = Console.ReadLine() ?? "";
                            }
                        }
                    }

                    EventService.UpdateEvent(evt, title, startTime, endTime, location, category, Department);
                    Console.WriteLine($"Successfully updated event: {evt.Title}");
                    break;

                case "delete":
                    EventService.DeleteEvent(evt.EventId);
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

            EventService.CreateEvent(title, startTime, endTime, location, category, department);
            Console.WriteLine($"Event '{title}' created successfully. Event ID: {EventService.GetAllEvents().Count}");
            ManagedEvents.Add(EventService.GetAllEvents().Last());
        }

        public bool CanManageEvent(Event evt)
        {
            return evt.Department == Department || ManagedEvents.Any(e => e.EventId == evt.EventId);
        }

        public List<Event> GetManagedEventsForDepartment()
        {
            return ManagedEvents.Where(e => e.Department == Department).ToList();
        }

        public override void UpdateUser()
        {
            Console.WriteLine("\n=== Update Staff Profile ===");
            Console.WriteLine("1. Update Name");
            Console.WriteLine("2. Update Email");
            Console.WriteLine("3. Update Username");
            Console.WriteLine("4. Update Department");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Select an option: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        Console.Write("Enter new name: ");
                        Name = Console.ReadLine() ?? Name;
                        break;
                    case 2:
                        Console.Write("Enter new email: ");
                        Email = Console.ReadLine() ?? Email;
                        break;
                    case 3:
                        Console.Write("Enter new username: ");
                        UserName = Console.ReadLine() ?? UserName;
                        break;
                    case 4:
                        Console.Write("Enter new department: ");
                        Department = Console.ReadLine() ?? Department;
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
                Console.WriteLine("Profile updated successfully!");
            }
        }
    }
}
