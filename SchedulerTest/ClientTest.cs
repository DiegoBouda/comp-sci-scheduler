using Scheduler;
[TestClass]
public class ClientTests
{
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