namespace SchedulerTest;
using Scheduler;
[TestClass]
public class EventTest
{
    private DateTime _testDate;

    [TestInitialize]
    public void Setup()
    {
        _testDate = new DateTime(2024, 4, 1, 10, 0, 0);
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

    [TestMethod]
    public void TestAddReminder()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        evt.AddReminder("Test Reminder", _testDate.AddMinutes(30));
        
        Assert.AreEqual(1, evt.Reminders.Count);
        Assert.AreEqual("Test Reminder", evt.Reminders[0].Message);
        Assert.AreEqual(_testDate.AddMinutes(30), evt.Reminders[0].NotifyTime);
    }

    [TestMethod]
    public void TestRemoveReminder()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        evt.AddReminder("Test Reminder", _testDate.AddMinutes(30));
        var reminder = evt.Reminders[0];
        
        evt.RemoveReminder(reminder);
        
        Assert.AreEqual(0, evt.Reminders.Count);
    }

    [TestMethod]
    public void TestAddCheckIn()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        var checkIn = new CheckIn
        {
            CheckInId = 1,
            UserId = 1,
            EventId = 1,
            CheckInTime = _testDate,
            Status = "Registered",
            Event = evt
        };
        
        evt.AddCheckIn(checkIn);
        
        Assert.AreEqual(1, evt.CheckIns.Count);
        Assert.AreEqual(1, evt.CheckIns[0].UserId);
        Assert.AreEqual(1, evt.CheckIns[0].EventId);
    }

    [TestMethod]
    public void TestRemoveCheckIn()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        var checkIn = new CheckIn
        {
            CheckInId = 1,
            UserId = 1,
            EventId = 1,
            CheckInTime = _testDate,
            Status = "Registered",
            Event = evt
        };
        evt.AddCheckIn(checkIn);
        
        evt.RemoveCheckIn(checkIn);
        
        Assert.AreEqual(0, evt.CheckIns.Count);
    }

    [TestMethod]
    public void TestIsFull()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        Assert.IsFalse(evt.IsFull());
        
        for (int i = 0; i < evt.MaxCapacity; i++)
        {
            var checkIn = new CheckIn
            {
                CheckInId = i + 1,
                UserId = i + 1,
                EventId = 1,
                CheckInTime = _testDate,
                Status = "Registered",
                Event = evt
            };
            evt.AddCheckIn(checkIn);
        }
        
        Assert.IsTrue(evt.IsFull());
    }

    [TestMethod]
    public void TestIsOverlapping()
    {
        Event evt = new Event(1, "Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        Assert.IsTrue(evt.IsOverlapping(_testDate.AddMinutes(30), _testDate.AddHours(2)));
        
        Assert.IsTrue(evt.IsOverlapping(_testDate.AddMinutes(-30), _testDate.AddMinutes(30)));
        
        Assert.IsFalse(evt.IsOverlapping(_testDate.AddHours(2), _testDate.AddHours(3)));
    }
}   