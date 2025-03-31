using System;
using System.Collections.Generic;

namespace Scheduler
{
    public interface IReminderService
    {
        void AddReminder(Reminder reminder);
        List<Reminder> GetRemindersByUserId(int userId);
        void SendReminders();
        void SendReminder(int reminderId);
        List<Reminder> GetRemindersForEvent(int eventId);
    }
}