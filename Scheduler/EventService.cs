public class EventService
{
    public List<Event> Events { get; set; } // List of all events

    // Methods
    public List<Event> GetAllEvents() { /*Retrieves all events */ }
    public Event CreateEvent(string title, DateTime startTime, DateTime endTime, string location, string category) { }
    public void UpdateEvent(Event updatedEvent) { /*updates an event */ }
    public void DeleteEvent(int eventId) { /*deletes an event by id */ }
    public List<Event> FilterEventsByCategory(string category) { /* Filters events by category */ }
    public List<Event> RecommendEvents(int userId) { /*Events recommanding */ }
    public int GetTotalCheckInDays(int userId, DateTime month) { /*gets user total chekin for a month */ }
}
