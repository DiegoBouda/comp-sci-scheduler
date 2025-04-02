using System;
using System.Collections.Generic;

namespace Scheduler
{
    public class Client : User
    {
        public string PreferredEventCategory { get; set; } 

        public Client(int userId, string userName, string name, string email, DateTime dateJoined, string preferredEventCategory, EventService eventService)
        {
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

        public override void ViewEvents()
        {
            List<Event> events;

            if (!string.IsNullOrEmpty(PreferredEventCategory))
            {
                events = EventService.FilterEventsByCategory(PreferredEventCategory);
                Console.WriteLine($"\nShowing events for category: {PreferredEventCategory}");
            }
            else
            {
                events = EventService.GetAllEvents();
                Console.WriteLine("\nShowing all events:");
            }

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

            if (!IsEligibleForEvents())
            {
                throw new InvalidOperationException("You are not eligible to register for events at this time");
            }

            try
            {
                var checkIn = new CheckIn(CheckIns.Count + 1, UserId, evt);
                CheckIns.Add(checkIn);
                Console.WriteLine($"Successfully registered for event: {evt.Title}");
                Console.WriteLine($"Registration time: {checkIn.CheckInTime}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Registration failed: {e.Message}");
            }

            Console.WriteLine($"Successfully registered for event: {evt.Title}");
            
        }

        public bool IsEligibleForEvents()
        {
            var eventService = new EventService();
            
            int checkInsThisMonth = eventService.GetTotalCheckInDays(UserId, DateTime.Now);
            
            return checkInsThisMonth < 5 || 
                   DateJoined.AddMonths(6) <= DateTime.Now;
        }
    }
}
