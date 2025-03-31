using System;
using System.Collections.Generic;

namespace Scheduler
{
    public interface IEventService
    {
        List<Event> GetAllEvents();
        Event GetEventById(int eventId);
        Event CreateEvent(string title, DateTime startTime, DateTime endTime, string location, string category);
        void UpdateEvent(Event updatedEvent);
        void DeleteEvent(int eventId);
        List<Event> FilterEventsByCategory(string category);
        List<Event> RecommendEvents(int userId);
        int GetTotalCheckInDays(int userId, DateTime month);
    }
} 