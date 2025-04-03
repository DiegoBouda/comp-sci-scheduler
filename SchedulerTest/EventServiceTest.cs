namespace SchedulerTest;

using Scheduler;
[TestClass]
public class EventServiceTest
{
    private EventService _eventService;
    private DateTime _testDate;

    [TestInitialize]
    public void Setup()
    {
        _eventService = new EventService();
        _testDate = DateTime.Now.AddDays(1); // Set to tomorrow
    }

    [TestMethod]
    public void TestCreateEvent()
    {
        _eventService.CreateEvent("Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        Assert.AreEqual(1, _eventService.GetAllEvents().Count);
        Assert.AreEqual("Event 1", _eventService.GetAllEvents()[0].Title);
    }

    [TestMethod]
    public void TestDeleteEvent()
    {
        _eventService.CreateEvent("Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        _eventService.DeleteEvent(1);
        
        Assert.AreEqual(0, _eventService.GetAllEvents().Count);
    }

    [TestMethod]
    public void TestGetAllEvents()
    {
        _eventService.CreateEvent("Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        Assert.AreEqual(1, _eventService.GetAllEvents().Count);
        Assert.AreEqual("Event 1", _eventService.GetAllEvents()[0].Title);
    }

    [TestMethod]
    public void TestGetEventById()
    {
        _eventService.CreateEvent("Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        var evt = _eventService.GetEventById(1);
        
        Assert.IsNotNull(evt);
        Assert.AreEqual("Event 1", evt.Title);
    }

    [TestMethod]
    public void TestFilterEventsByCategory()
    {
        _eventService.CreateEvent("Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        _eventService.CreateEvent("Event 2", _testDate, _testDate.AddHours(1), "Location 2", "Category 2", "Department 1");
        
        var filteredEvents = _eventService.FilterEventsByCategory("Category 1");
        
        Assert.AreEqual(1, filteredEvents.Count);
        Assert.AreEqual("Event 1", filteredEvents[0].Title);
    }

    [TestMethod]
    public void TestRecommendEvents()
    {
        _eventService.CreateEvent("Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        var recommendedEvents = _eventService.RecommendEvents(1);
        
        Assert.IsTrue(recommendedEvents.Count > 0);
    }

    [TestMethod]
    public void TestGetTotalCheckInDays()
    {
        _eventService.CreateEvent("Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
        var totalDays = _eventService.GetTotalCheckInDays(1, _testDate);
        
        Assert.AreEqual(0, totalDays);
    }

    // [TestMethod]
    // public void TestAddReminderToEvent()
    // {
    //     _eventService.CreateEvent("Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
    //     var reminderTime = _testDate.AddMinutes(-30);
    //     if (reminderTime <= DateTime.Now)
    //     {
    //         reminderTime = DateTime.Now.AddMinutes(1);
    //     }
    //     _eventService.AddReminderToEvent(1, "Test Reminder", reminderTime);
        
    //     var evt = _eventService.GetEventById(1);
    //     Assert.AreEqual(1, evt.Reminders.Count);
    //     Assert.AreEqual("Test Reminder", evt.Reminders[0].Message);
    // }

    // [TestMethod]
    // public void TestRemoveReminderFromEvent()
    // {
    //     _eventService.CreateEvent("Event 1", _testDate, _testDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        
    //     var reminderTime = _testDate.AddMinutes(-30);
    //     if (reminderTime <= DateTime.Now)
    //     {
    //         reminderTime = DateTime.Now.AddMinutes(1);
    //     }
    //     _eventService.AddReminderToEvent(1, "Test Reminder", reminderTime);
        
    //     var evt = _eventService.GetEventById(1);
    //     var reminderId = evt.Reminders[0].ReminderId;
        
    //     _eventService.RemoveReminderFromEvent(1, reminderId);
        
    //     evt = _eventService.GetEventById(1);
    //     Assert.AreEqual(0, evt.Reminders.Count);
    // }
}       