using Scheduler;
[TestClass]
public class ReminderTests
{
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Reminder_WithPastTime_ThrowArgumentException()
    {
        Room room = new Office();
        Event testEvent = new Event(1, "test", DateTime.Now.AddHours(1), DateTime.Now.AddHours(2), room, EventCategory.Workshop, Department.IT);
        DateTime pastTime = DateTime.Now.AddHours(-1);
        new Reminder(2, pastTime, "Past", testEvent);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Reminder_WithEmptyMessage_ThrowArgumentException()
    {
        Room room = new Office();
        Event testEvent = new Event(1, "test", DateTime.Now.AddHours(1), DateTime.Now.AddHours(2), room, EventCategory.Meeting, Department.IT);
        new Reminder(3, DateTime.Now.AddMinutes(10), "", testEvent);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Reminder_WithNullEvent_ThrowArugmentException()
    {
        new Reminder(4, DateTime.Now.AddMinutes(10), "message", null);
    }
  
}