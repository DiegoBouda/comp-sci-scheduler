namespace Scheduler
{
    public class ReminderService
    {
        private readonly SchedulerContext _context;
        public ReminderService(SchedulerContext context)
        {
            _context = context;
        }

        public Reminder CreateDefaultReminderForEvent(Event evt, User user)
        {
            if (!evt.DefaultReminderOffset.HasValue)
            {
                throw new InvalidOperationException("This event has no default reminder offset.");
            }

            var notifyTime = evt.StartTime - evt.DefaultReminderOffset.Value;

        if (notifyTime <= DateTime.Now)
            throw new InvalidOperationException("Default reminder time has already passed.");

        var reminder = new Reminder
        {
            NotifyTime = notifyTime,
            Message = $"Reminder: {evt.Title} is starting soon!",
            Event = evt,
            EventId = evt.EventId,
            User = user,
            UserId = user.UserId
        };

        _context.Reminders.Add(reminder);
        _context.SaveChanges();
        reminder.StartReminder();
        return reminder;
        }

        public Reminder CreateCustomReminder(Event evt, User user, string message, TimeSpan offsetBeforeStart)
        {
            var notifyTime = evt.StartTime - offsetBeforeStart;

            if (notifyTime <= DateTime.Now)
                throw new InvalidOperationException("Reminder time is in the past.");

            var reminder = new Reminder
            {
                NotifyTime = notifyTime,
                Message = message,
                Event = evt,
                EventId = evt.EventId,
                User = user,
                UserId = user.UserId
            };

            _context.Reminders.Add(reminder);
            _context.SaveChanges();
            reminder.StartReminder();
            return reminder;
        }

        public void RemoveReminder(Reminder reminder)
        {
            _context.Reminders.Remove(reminder);
            _context.SaveChanges();
        }

        public int GetTotalCheckInForEvent(int eventId)
        {
            return _context.CheckIns.Count(c => c.EventId == eventId);
        }
        
    }
}