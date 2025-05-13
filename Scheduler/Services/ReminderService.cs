using System;
using System.Linq;
using Scheduler.Data;
using Scheduler.Models;
namespace Scheduler.Services
{
    public class ReminderService
    {
        public ReminderService(){}

        public static Reminder CreateDefaultReminderForEvent(Event evt, User user, SchedulerContext context, NotificationService notificationService)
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
            UserId = user.UserId,
            NotificationService = notificationService
        };

        context.Reminders.Add(reminder);
        context.SaveChanges();
        reminder.StartReminder();
        return reminder;
        }

        public static Reminder CreateCustomReminder(Event evt, User user, string message, TimeSpan offsetBeforeStart, SchedulerContext context)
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

            context.Reminders.Add(reminder);
            context.SaveChanges();
            reminder.StartReminder();
            return reminder;
        }

        public static void RemoveReminder(Reminder reminder, SchedulerContext context)
        {
            context.Reminders.Remove(reminder);
            context.SaveChanges();
        }

        public static int GetTotalCheckInForEvent(int eventId, SchedulerContext context)
        {
            return context.CheckIns.Count(c => c.EventId == eventId);
        }
        
    }
}