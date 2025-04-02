using Scheduler;
[TestClass]
public class ReminderTests
{
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Reminder_WithPastTime_ThrowException()
    {
        Event testEvent = new Event(1, "Test Event", DateTime.Now.AddHours(1), DateTime.Now.AddHours(2), "Room A", "Meeting", "Department A");
        DateTime pastTime = DateTime.Now.AddHours(-1);
        new Reminder(2, pastTime, "Past", testEvent);
    }
}