using Scheduler;
[TestClass]
public class CheckInTests
{
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CheckIn_AfterEventTime_ThrowInvalidOperationException()
    {
        var pastEvent = new Event(1, "past", DateTime.Now.AddHours(-2), DateTime.Now.AddHours(-1), "Room A", "Meeting", "Department A");
        CheckIn checkIn = new CheckIn(2, 2, pastEvent);
    }
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void CheckIn_FullEvent_ThrowInvalidOperationException()
    {
        Event fullEvent = new Event(1, "full", DateTime.Now.AddMinutes(-10), DateTime.Now.AddMinutes(50), "Room A", "Meeting", "Department A");
        for (int i = 0; i < fullEvent.MaxCapacity; i++)
        {
            fullEvent.AddCheckIn(new CheckIn(i, 1, fullEvent));
        }
            
    }
}