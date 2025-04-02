namespace SchedulerTest;

using Scheduler;
[TestClass]
public class ClientTest
{
    [TestMethod]
    public void TestCreateClient()
    {
        DateTime testDate = new DateTime(2024, 4, 1, 21, 37, 58);
        Client client = new Client(1, "johndoe", "John Doe", "john.doe@example.com", testDate, "Science");
        Assert.AreEqual(1, client.UserId);
        Assert.AreEqual("John Doe", client.Name);
        Assert.AreEqual("john.doe@example.com", client.Email);
        Assert.AreEqual(testDate, client.DateJoined);
        Assert.AreEqual("Science", client.PreferredEventCategory);
    }

    [TestMethod]
    public void TestViewEvents()
    {
        Client client = new Client(1, "John", "Doe", "john.doe@example.com", DateTime.Now, "Science");
        List<Event> events = new List<Event>();
        events.Add(new Event(1, "Event 1", DateTime.Now, DateTime.Now.AddHours(1), "Location 1", "Category 1", "Department 1"));
        client.ViewEvents();
    }

    [TestMethod]
    public void TestRegisterForEvent()
    {
        Client client = new Client(1, "John", "Doe", "john.doe@example.com", DateTime.Now, "Science");
        DateTime futureDate = DateTime.Now.AddDays(1);
        Event evt = new Event(1, "Event 1", futureDate, futureDate.AddHours(1), "Location 1", "Category 1", "Department 1");
        client.RegisterForEvent(evt);
    }

    [TestMethod]
    public void TestGetCheckInsForMonth()
    {
        Client client = new Client(1, "John", "Doe", "john.doe@example.com", DateTime.Now, "Science");
        DateTime currentMonth = DateTime.Now;
        client.GetCheckInsForMonth(currentMonth);
    }

    [TestMethod]
    public void TestUpdateUser()
    {
        DateTime testDate = new DateTime(2024, 4, 1, 21, 37, 58);
        Client client = new Client(1, "John", "Doe", "john.doe@example.com", testDate, "Science");

        string simulatedInput = "1\nNew Name\n";
        using (StringReader stringReader = new StringReader(simulatedInput))
        {
            Console.SetIn(stringReader);

            client.UpdateUser();
        }

        Assert.AreEqual("New Name", client.Name);
    }
    
}