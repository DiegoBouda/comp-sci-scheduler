using System;
using System.Collections.Generic;

namespace Scheduler
{
    public class Client : User
    {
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
                // to create the check-in
                var checkIn = new CheckIn(CheckIns.Count + 1, this, evt);
                CheckIns.Add(checkIn);
                ReserveTimeSlot(timeSlot);
                
                // to SAVE to database
                using (var context = new SchedulerContext())
                {
                    context.CheckIns.Add(checkIn);
                    context.SaveChanges();
                }
                
                Console.WriteLine($"Successfully registered for event: {evt.Title}");
                Console.WriteLine($"Registration time: {checkIn.CheckInTime}");
                evt.SetupDefaultReminderForUser();
            }

            catch (Exception e)
            {
                Console.WriteLine($"Registration failed: {e.Message}");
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
                Console.WriteLine("Profile updated successfully!");
            }
        }
    }
}
