namespace SchedulerTest;

using Scheduler;
[TestClass]
public class ClientTest
{
    private DateTime _testDate = DateTime.Now;
    private EventService _eventService = new EventService();

    [TestMethod]
    public void TestCreateClient()
    {
        DateTime testDate = new DateTime(2024, 4, 1, 21, 37, 58);
        Client client = new Client(1, "johndoe", "John Doe", "john.doe@example.com", testDate, "Science", _eventService);
        Assert.AreEqual(1, client.UserId);
        Assert.AreEqual("John Doe", client.Name);
        Assert.AreEqual("john.doe@example.com", client.Email);
        Assert.AreEqual(testDate, client.DateJoined);
        Assert.AreEqual("Science", client.PreferredEventCategory);
    }

    [TestMethod]
    public void TestViewEvents()
    {
        Client client = new Client(1, "John", "Doe", "john.doe@example.com", DateTime.Now, "Science", _eventService);
        List<Event> events = new List<Event>();
        events.Add(new Event(1, "Event 1", DateTime.Now, DateTime.Now.AddHours(1), "Location 1", "Category 1", "Department 1"));
        client.ViewEvents();
    }

    [TestMethod]
    public void TestRegisterForEvent()
    {
        Client client = new Client(1, "John", "Doe", "john.doe@example.com", DateTime.Now, "Science", _eventService);
        DateTime futureDate = DateTime.Now.AddDays(1);
        Event evt = new Event(1, "Event 1", futureDate, futureDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        client.RegisterForEvent(evt);
    }

    [TestMethod]
    public void TestGetCheckInsForMonth()
    {
        Client client = new Client(1, "John", "Doe", "john.doe@example.com", DateTime.Now, "Science", _eventService);
        DateTime currentMonth = DateTime.Now;
        client.GetCheckInsForMonth(currentMonth);
    }

    [TestMethod]
    public void TestUpdateUser()
    {
        DateTime testDate = new DateTime(2024, 4, 1, 21, 37, 58);
        Client client = new Client(1, "John", "Doe", "john.doe@example.com", testDate, "Science", _eventService);

        string simulatedInput = "1\nNew Name\n";
        using (StringReader stringReader = new StringReader(simulatedInput))
        {
            Console.SetIn(stringReader);
            client.UpdateUser();
        }

        Assert.AreEqual("New Name", client.Name);
    }

    [TestMethod]
    public void TestCreateClientWithInvalidInputs()
    {
        Assert.ThrowsException<ArgumentException>(() => 
            new Client(1, "testuser", "", "test@email.com", _testDate, "Sports", _eventService));

        Assert.ThrowsException<ArgumentException>(() => 
            new Client(1, "", "Test User", "test@email.com", _testDate, "Sports", _eventService));

        Assert.ThrowsException<ArgumentException>(() => 
            new Client(1, "testuser", "Test User", "invalidemail", _testDate, "Sports", _eventService));

        Assert.ThrowsException<ArgumentException>(() => 
            new Client(1, "testuser", "Test User", "", _testDate, "Sports", _eventService));

        Assert.ThrowsException<ArgumentException>(() => 
            new Client(1, "testuser", "Test User", "test@email.com", _testDate, "", _eventService));

        Assert.ThrowsException<ArgumentException>(() => 
            new Client(0, "testuser", "Test User", "test@email.com", _testDate, "Sports", _eventService));
    }

    [TestMethod]
    public void RegisterForEvent_RegisterSuccessfully()
    {
        EventService eventService= new EventService();
        var testEvent = new Event(1, "event", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), "A", "A", "A");
        Client client = new Client(1, "user", "name", "a@b.com", DateTime.Now.AddMonths(-7), "A", eventService);
        client.RegisterForEvent(testEvent);
        Assert.AreEqual(1, client.CheckIns.Count);
        Assert.AreEqual(testEvent.EventId, client.CheckIns[0].Event.EventId);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void RegisterForEvent_EventIsNull_ThrowArgumentNullException()
    {
        EventService eventService = new EventService();
        Client client = new Client(1, "user", "name", "a@b.com", DateTime.Now.AddMonths(-7), "A", eventService);
        client.RegisterForEvent(null);
    }
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void RegisterForEvent_EventIsInPast_ThrowInvalidOperationException()
    {
        EventService eventService = new EventService();
        Client client = new Client(1, "user", "name", "a@b.com", DateTime.Now.AddMonths(-7), "A", eventService);
        var pastEvent = new Event(2, "Old Event", DateTime.Now.AddDays(-1), DateTime.Now, "A", "A", "A");
        client.RegisterForEvent(pastEvent);
    }

    // [TestMethod]
    // [ExpectedException(typeof(InvalidOperationException))]
    // public void RegisterForEvent_NotEligible_ThrowInvalidOperationException()
    // {
    //     EventService eventService = new EventService();
    //     Client client = new Client(1, "user", "name", "a@b.com", DateTime.Now, "A", eventService);
    //     var testEvent = new Event(1, "event", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), "A", "A", "A");
    //     client.RegisterForEvent(testEvent);
    // }


}