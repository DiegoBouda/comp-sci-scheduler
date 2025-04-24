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
        Room room= new Office(1,"name", "name");
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), room, EventCategory.Workshop,  Department.IT);
        
        Assert.AreEqual(1, evt.EventId);
        Assert.AreEqual("Event 1", evt.Title);
        Assert.AreEqual(_testDate, evt.StartTime);
        Assert.AreEqual(_testDate.AddHours(1), evt.EndTime);
        Assert.AreEqual(room, evt.Location);
        Assert.AreEqual(EventCategory.Workshop, evt.Category);
        Assert.AreEqual(Department.IT, evt.Department);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TestConstructor_InvalidEventId()
    {
        Room room = new Office();
        new Event(0, "Title", DateTime.Now, DateTime.Now.AddHours(1), room, EventCategory.Meeting, Department.IT);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TestConstructor_StartTimeAfterEndTime()
    {
        Room room = new Office();
        new Event(1, "Meeting", DateTime.Now.AddHours(2), DateTime.Now.AddHours(1), room, EventCategory.Meeting, Department.IT);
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

    // [TestMethod]
    // public void TestAddCheckIn()
    // {
    //     Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
    //     var checkIn = new CheckIn(1, 1, evt);
        
    //     Assert.AreEqual(1, evt.CheckIns.Count);
    //     Assert.AreEqual(1, evt.CheckIns[0].UserId);
    //     Assert.AreEqual(1, evt.CheckIns[0].EventId);
    // }

    // [TestMethod]
    // public void TestRemoveCheckIn()
    // {
    //     Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
    //     var checkIn = new CheckIn(1, 1, evt);
        
    //     evt.RemoveCheckIn(checkIn);
        
    //     Assert.AreEqual(0, evt.CheckIns.Count);
    // }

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
        Room office = new Office();
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), office, EventCategory.Other, Department.IT);
        
        Assert.IsTrue(evt.IsOverlapping(_testDate.AddMinutes(30), _testDate.AddHours(2)));
        
        Assert.IsTrue(evt.IsOverlapping(_testDate.AddMinutes(-30), _testDate.AddMinutes(30)));
        
        Assert.IsFalse(evt.IsOverlapping(_testDate.AddHours(2), _testDate.AddHours(3)));
    }
}   