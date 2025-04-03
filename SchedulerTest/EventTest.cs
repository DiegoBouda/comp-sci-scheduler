namespace SchedulerTest;
using Scheduler;
[TestClass]
public class EventTest
{
    private DateTime _testDate;

    [TestInitialize]
    public void Setup()
    {
        _testDate = DateTime.Now.AddDays(1); 
    }

    [TestMethod]
    public void TestCreateEvent()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        Assert.AreEqual(1, evt.EventId);
        Assert.AreEqual("Event 1", evt.Title);
        Assert.AreEqual(_testDate, evt.StartTime);
        Assert.AreEqual(_testDate.AddHours(1), evt.EndTime);
        Assert.AreEqual("Location 1", evt.Location);
        Assert.AreEqual("Category 1", evt.Category);
        Assert.AreEqual("Department 1", evt.Department);
    }

    // [TestMethod]
    // public void TestAddReminder()
    // {
    //     Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
    //     // Set reminder time to 30 minutes before event start, but ensure it's in the future
    //     var reminderTime = _testDate.AddMinutes(-30);
    //     if (reminderTime <= DateTime.Now)
    //     {
    //         reminderTime = DateTime.Now.AddMinutes(1);
    //     }
    //     evt.AddReminder("Test Reminder", reminderTime);
        
    //     Assert.AreEqual(1, evt.Reminders.Count);
    //     Assert.AreEqual("Test Reminder", evt.Reminders[0].Message);
    //     Assert.AreEqual(reminderTime, evt.Reminders[0].NotifyTime);
    // }

    // [TestMethod]
    // public void TestRemoveReminder()
    // {
    //     Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
    //     var reminderTime = _testDate.AddMinutes(-30);
    //     if (reminderTime <= DateTime.Now)
    //     {
    //         reminderTime = DateTime.Now.AddMinutes(1);
    //     }
    //     evt.AddReminder("Test Reminder", reminderTime);
        
    //     var reminder = evt.Reminders[0];
        
    //     evt.RemoveReminder(reminder);
        
    //     Assert.AreEqual(0, evt.Reminders.Count);
    // }

    [TestMethod]
    public void TestAddCheckIn()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        var checkIn = new CheckIn(1, 1, evt);
        
        Assert.AreEqual(1, evt.CheckIns.Count);
        Assert.AreEqual(1, evt.CheckIns[0].UserId);
        Assert.AreEqual(1, evt.CheckIns[0].EventId);
    }

    [TestMethod]
    public void TestRemoveCheckIn()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        var checkIn = new CheckIn(1, 1, evt);
        
        evt.RemoveCheckIn(checkIn);
        
        Assert.AreEqual(0, evt.CheckIns.Count);
    }

    // [TestMethod]
    // public void TestIsFull()
    // {
    //     Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
    //     Assert.IsFalse(evt.IsFull());
        
    //     for (int i = 0; i < evt.MaxCapacity - 1; i++)
    //     {
    //         var checkIn = new CheckIn(i + 1, i + 1, evt);
    //         evt.AddCheckIn(checkIn);
    //     }
        
    //     Assert.IsFalse(evt.IsFull());
        
    //     var lastCheckIn = new CheckIn(evt.MaxCapacity, evt.MaxCapacity, evt);
    //     evt.AddCheckIn(lastCheckIn);
        
    //     Assert.IsTrue(evt.IsFull());
    // }

    [TestMethod]
    public void TestIsOverlapping()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        Assert.IsTrue(evt.IsOverlapping(_testDate.AddMinutes(30), _testDate.AddHours(2)));
        
        Assert.IsTrue(evt.IsOverlapping(_testDate.AddMinutes(-30), _testDate.AddMinutes(30)));
        
        Assert.IsFalse(evt.IsOverlapping(_testDate.AddHours(2), _testDate.AddHours(3)));
    }
}   