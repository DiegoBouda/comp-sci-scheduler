public interface IEventService
{
    List<Event> GetAllEvents();
    Event CreateEvent(string title, DateTime startTime, DateTime endTime, string location, string category);
    void UpdateEvent(Event updatedEvent);
    void DeleteEvent(int eventId);
    List<Event> FilterEventsByCategory(string category);
    List<Event> RecommendEvents(int userId);
}