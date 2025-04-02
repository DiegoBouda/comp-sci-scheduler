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
            if (userId <= 0)
                throw new ArgumentException("User ID must be positive", nameof(userId));
            
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("Username cannot be empty", nameof(userName));
            
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));
            
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Invalid email format", nameof(email));
            
            if (string.IsNullOrWhiteSpace(department))
                throw new ArgumentException("Department cannot be empty", nameof(department));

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

                        Console.WriteLine("Enter new start time (MM/dd/yyyy HH:mm) or press Enter to keep current: ");
                        DateTime startTime = evt.StartTime;
                        string startTimeInput = Console.ReadLine() ?? "";
                        if (!string.IsNullOrEmpty(startTimeInput))
                        {
                            while (!DateTime.TryParse(startTimeInput, out startTime))
                            {
                                Console.WriteLine("Invalid format. Please enter a valid date/time or press Enter to keep current.");
                                startTimeInput = Console.ReadLine() ?? "";
                            }
                        }

                        Console.WriteLine("Enter new end time (MM/dd/yyyy HH:mm) or press Enter to keep current: ");
                        DateTime endTime = evt.EndTime;
                        string endTimeInput = Console.ReadLine() ?? "";
                        if (!string.IsNullOrEmpty(endTimeInput))
                        {
                            while (!DateTime.TryParse(endTimeInput, out endTime) || endTime <= startTime)
                            {
                                Console.WriteLine("End time must be after start time. Please enter a valid date/time or press Enter to keep current.");
                                endTimeInput = Console.ReadLine() ?? "";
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

        public override void UpdateUser()
        {
            Console.WriteLine("\n=== Update Staff Profile ===");
            Console.WriteLine("1. Update Name");
            Console.WriteLine("2. Update Username");
            Console.WriteLine("3. Update Email");
            Console.WriteLine("4. Update Department");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Select an option: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        Console.Write("Enter new name: ");
                        string newName = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(newName))
                        {
                            Console.WriteLine("Name cannot be empty!");
                            return;
                        }
                        Name = newName;
                        break;
                    case 2:
                        Console.WriteLine("Enter new username: ");
                        string newUsername = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(newUsername))
                        {
                            Console.WriteLine("Username cannot be empty!");
                            return;
                        }
                        UserName = newUsername;
                        break;
                    case 3:
                        Console.Write("Enter new email: ");
                        string newEmail = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(newEmail) || !newEmail.Contains("@"))
                        {
                            Console.WriteLine("Invalid email format!");
                            return;
                        }
                        Email = newEmail;
                        break;
                    case 4:
                        Console.Write("Enter new department: ");
                        string newDepartment = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(newDepartment))
                        {
                            Console.WriteLine("Department cannot be empty!");
                            return;
                        }
                        Department = newDepartment;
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
