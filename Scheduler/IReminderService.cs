public interface IReminderService
{
    void SendReminder(int reminderId);
    List<Reminder> GetRemindersForEvent(int eventId);
}