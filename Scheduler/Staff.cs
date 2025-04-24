using System;
using System.Collections.Generic;
using System.Linq;

namespace Scheduler
{
    public class Staff : User
    {
        public int StaffId { get; set; }
        public Department Department { get; set; }
        public List<Event> ManagedEvents { get; set; }
    

        public Staff(int userId, string userName, string name, string email, DateTime dateJoined, Department department, EventService eventService)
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
        public Staff() {}
                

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
           
            if (!IsAvailable(evt.StartTime, evt.EndTime))
            {
                Console.WriteLine("Staff is not available during the event time.");
                return;
            }
             try
            {
                using (var context = new SchedulerContext())
                {
                    // First verify the User exists in the database
                    var dbUser = context.Users.Find(this.UserId);
                    if (dbUser == null)
                    {
                        Console.WriteLine("Error: User not found in database");
                        return;
                    }
                    
                    // Create a check-in record with appropriate foreign keys
                    var checkIn = new CheckIn
                    {
                        CheckInTime = DateTime.Now,
                        UserId = this.UserId,
                        EventId = evt.EventId,
                        Status = "Checked In",
                        ClientUserId = this.UserId,  // For Client user
                        StaffUserId = context.Staffs.First().UserId  // Need to reference a valid Staff ID
                    };
                    
                    context.CheckIns.Add(checkIn);
                    context.SaveChanges();
                    
                    // Update in-memory state
                    CheckIns.Add(checkIn);
                    ReserveTimeSlot(new TimeSlot(evt.StartTime, evt.EndTime));
                    
                    Console.WriteLine($"Successfully registered for event: {evt.Title}");
                    Console.WriteLine($"Registration time: {checkIn.CheckInTime}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Registration failed: {e.Message}");
                if (e.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {e.InnerException.Message}");
                }
                return;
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

                    Console.Write("Enter room type (Classroom/Office): ");
                    string roomType = Console.ReadLine();
                    Console.Write("Enter room name: ");
                    string roomName = Console.ReadLine();
                    Room location = roomType.ToLower() switch
                    {
                        "classroom" => new Classroom(evt.Location.RoomId, roomName, 30),
                        "office" => new Office(evt.Location.RoomId, roomName, this.Name),
                        _ => throw new ArgumentException("Invalid room type")
                    };

                    Console.WriteLine("Enter new category (press Enter to keep current): ");
                    string categoryInput = Console.ReadLine();
                    EventCategory category = string.IsNullOrEmpty(categoryInput) ? evt.Category : Enum.Parse<EventCategory>(categoryInput);
                    
                    Console.WriteLine("Enter new start time (MM/dd/yyyy HH:mm) or press Enter to keep current: ");
                    DateTime startTime = evt.StartTime;
                    DateTime endTime = evt.EndTime;
                    string startInput = Console.ReadLine();
                    if (!string.IsNullOrEmpty(startInput))
                    {
                        if (!DateTime.TryParse(startInput, out startTime))
                            throw new ArgumentException("Invalid start time format");

                        if (startTime < DateTime.Now)
                            throw new ArgumentException("Start time cannot be in the past");

                        Console.Write("Enter new end time (MM/dd/yyyy HH:mm) or press Enter to keep current: ");
                        string endInput = Console.ReadLine();
                        if (!string.IsNullOrEmpty(endInput))
                        {
                            if (!DateTime.TryParse(endInput, out endTime) || endTime <= startTime)
                                throw new ArgumentException("End time must be after start time");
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

            Console.Write("Enter room type (Classroom/Office): ");
            string roomType = Console.ReadLine();
            Console.Write("Enter room name: ");
            string roomName = Console.ReadLine();
            Room location = roomType.ToLower() switch
            {
                "classroom" => new Classroom(0, roomName, 30),
                "office" => new Office(0, roomName, this.Name),
                _ => throw new ArgumentException("Invalid room type")
            };

            Console.Write("Enter event category: ");
            string categoryInput = Console.ReadLine();
            if (string.IsNullOrEmpty(categoryInput))
            {
                throw new ArgumentException("Event category cannot be empty");
            }
                
            EventCategory category = Enum.Parse<EventCategory>(categoryInput);

            Console.WriteLine("Enter department: ");
            string departmentInput = Console.ReadLine();
            if (string.IsNullOrEmpty(departmentInput))
            {
                throw new ArgumentException("Event department cannot be empty");
            }
            Department department = Enum.Parse<Department>(departmentInput);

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
            using (var context = new SchedulerContext())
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
                        string deptInput = Console.ReadLine();
                        if (!string.IsNullOrEmpty(deptInput))
                            Department = Enum.Parse<Department>(deptInput);
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
                context.Users.Update(this);
                context.SaveChanges();
                Console.WriteLine("Profile updated successfully!");
            }
        }
    }
}
