using Scheduler;
[TestClass]
public class CheckInTests
{
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CheckIn_AfterEventTime_ThrowInvalidOperationException()
    {
        Room room = new Office();
        var pastEvent = new Event(1, "past", DateTime.Now.AddHours(-2), DateTime.Now.AddHours(-1), room, EventCategory.Workshop, Department.IT);
        CheckIn checkIn = new CheckIn(2, 2, pastEvent);
    }
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CheckIn_FullEvent_ThrowInvalidOperationException()
    {
        Room room = new Office();
        Event fullEvent = new Event(1, "full", DateTime.Now.AddMinutes(-10), DateTime.Now.AddMinutes(50), room, EventCategory.Other, Department.Admission);
        for (int i = 0; i < fullEvent.MaxCapacity; i++)
        {
            fullEvent.AddCheckIn(new CheckIn(i, 1, fullEvent));
        }
            
    }
}