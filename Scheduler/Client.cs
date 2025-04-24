using System;
using System.Collections.Generic;

namespace Scheduler
{
    public class Client : User
    {
        public int ClientId { get; set; }
        public EventCategory PreferredEventCategory { get; set; } 
        public List<Reminder> Reminders { get; set; } = new List<Reminder>(); // Collection of reminders set by client

        public Client(int userId, string userName, string name, string email, DateTime dateJoined, EventCategory preferredEventCategory, EventService eventService)
        {
            if (userId <= 0)
                throw new ArgumentException("User ID must be positive", nameof(userId));
            
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("Username cannot be empty", nameof(userName));
            
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));
            
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Invalid email format", nameof(email));
            


            UserId = userId;
            UserName = userName;
            Name = name;
            Email = email;
            DateJoined = dateJoined;
            Role = "Client";
            PreferredEventCategory = preferredEventCategory;
            CheckIns = new List<CheckIn>();
            EventService = eventService;
        }
        public Client() {}
        
        public override void ViewEvents()
        {
            List<Event> events = EventService.FilterEventsByCategory(PreferredEventCategory);

            Console.WriteLine($"\nShowing events for category: {PreferredEventCategory}");

            foreach (var evt in events)
            {
                Console.WriteLine($"Event ID: {evt.EventId}");
                Console.WriteLine($"Title: {evt.Title}");
                Console.WriteLine($"Time: {evt.StartTime} - {evt.EndTime}");
                Console.WriteLine($"Location: {evt.Location}");
                Console.WriteLine($"Category: {evt.Category}");
                Console.WriteLine("------------------------");
            }
        }

        public override void RegisterForEvent(Event evt)
        {
            if (evt == null)
            {
                throw new ArgumentNullException(nameof(evt), "Event cannot be null");
            }

            if (evt.StartTime < DateTime.Now)
            {
                throw new InvalidOperationException("Cannot register for past events");
            }
            
            var timeSlot = new TimeSlot(evt.StartTime, evt.EndTime);
            if (!IsAvailable(evt.StartTime, evt.EndTime))
            {
                Console.WriteLine("Client is not available during the event time.");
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
            Console.WriteLine($"Successfully registered for event: {evt.Title}");  
        }


        public override void UpdateUser()
        {
            Console.WriteLine("\n=== Update Client Profile ===");
            Console.WriteLine("1. Update Name");
            Console.WriteLine("2. Update Username");
            Console.WriteLine("3. Update Email");
            Console.WriteLine("4. Update Preferred Event Category");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Select an option: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            using (var context = new SchedulerContext())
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
                        Console.Write("Enter new preferred event category: ");
                        string newCategory = Console.ReadLine();
                        if (Enum.TryParse(newCategory, true, out EventCategory parsedCategory))
                        {
                            PreferredEventCategory = parsedCategory;
                            Console.WriteLine("Preferred category updated successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid event category!");
                            return;
                        }
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
                // Save changes to the database or any other persistent storage
                context.Users.Update(this);
                context.SaveChanges();
                Console.WriteLine("Profile updated successfully!");
            }
        }
    }
}
