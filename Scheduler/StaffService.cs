using Microsoft.EntityFrameworkCore;
namespace Scheduler
{
    public class StaffService
    {
        private readonly SchedulerContext _context;
        private readonly EventService _eventService;
        
        public StaffService(SchedulerContext context, EventService eventService)
        {
            _context = context;
            _eventService = eventService;
        }

        public void AssignManagedEvent(Staff staff, Event managedEvent)
        {
            if (staff == null) throw new ArgumentNullException(nameof(staff));
            if (managedEvent == null) throw new ArgumentNullException(nameof(managedEvent));

            staff.ManagedEvents.Add(managedEvent);
            _context.Users.Update(staff);
            _context.SaveChanges();
        }
        public void UpdateEvent(Staff staff, int eventId, string title, Room room, EventCategory category, DateTime startTime, DateTime endTime)
        {
            var evt = _eventService.GetEventById(eventId);
            if (evt == null)
                throw new ArgumentException($"Event with ID {eventId} not found");

            _eventService.UpdateEvent(evt, title, startTime, endTime, room, category, staff.Department);
        }

        public void DeleteEvent(Staff staff, int eventId)
        {
            var evt = _eventService.GetEventById(eventId);
            if (evt == null)
                throw new ArgumentException($"Event with ID {eventId} not found");

            _eventService.DeleteEvent(eventId);
            staff.ManagedEvents.RemoveAll(e => e.EventId == eventId);
        }
        public void ShowManagedEvents(Staff staff)
        {
            var managedEvents = _context.Events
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