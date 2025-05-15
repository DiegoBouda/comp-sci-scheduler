/*using System;
using System.Linq;
using System.Collections.Generic;
using Scheduler.Models;
using Scheduler.Data;
using Scheduler.Services;

namespace SchedulerTest
{
    [TestClass]
    public class EventServiceTests
    {
        [TestMethod]
        public void FilterEventsByCategory_MatchingEvents_ReturnsCorrectEvents()
        {
            // Arrange
            var events = new List<Event>
            {
                new Event { EventId = 1, Category = EventCategory.Workshop },
                new Event { EventId = 2, Category = EventCategory.Seminar },
                new Event { EventId = 3, Category = EventCategory.Workshop }
            };

            // Act
            var workshopEvents = events.Where(e => e.Category == EventCategory.Workshop).ToList();
            /*
                The Where function in LINQ is a filtering method that:
                    Takes a condition() and applies it to each element in a collection
                    Returns a new collection containing only elements that meet the condition
                        in this case, it returns a collection with a category = workshop
            *//*

            // Assert
            Assert.AreEqual(2, workshopEvents.Count);
            Assert.IsTrue(workshopEvents.All(e => e.Category == EventCategory.Workshop));
        }

        [TestMethod]
        public void GetTotalCheckInDays_MultipleCheckIns_CalculatesCorrectly()
        {
            // Arrange
            var checkIns = new List<CheckIn>
            {
                new CheckIn { UserId = 1, CheckInTime = new DateTime(2024, 5, 1) },
                new CheckIn { UserId = 1, CheckInTime = new DateTime(2024, 5, 1, 14, 0, 0) },
                new CheckIn { UserId = 1, CheckInTime = new DateTime(2024, 5, 2) }
            };

            // Act
            var uniqueCheckInDays = checkIns
                .Where(c => c.CheckInTime.Month == 5 && c.CheckInTime.Year == 2024)
                .Select(c => c.CheckInTime.Date) //transforms each checkin to juts its date
                .Distinct() //removes duplicate
                .Count();

            // Assert
            Assert.AreEqual(2, uniqueCheckInDays);
        }

        [TestMethod]
        public void RecommendEvents_NonFullEvents_ReturnsLimitedEvents()
        {
            // Arrange
            var events = new List<Event>
            {
                new Event { EventId = 1, MaxCapacity = 10, CheckIns = new List<CheckIn>() },
                new Event { EventId = 2, MaxCapacity = 5, CheckIns = new List<CheckIn>() },
                new Event { EventId = 3, MaxCapacity = 10, CheckIns = new List<CheckIn> { new CheckIn() } }
            };

            // Act
            var recommendedEvents = events
                .Where(e => e.CheckIns.Count < e.MaxCapacity) // returns only events that aren't full
                .Take(5)
                .ToList();

            // Assert
            Assert.AreEqual(3, recommendedEvents.Count);
            Assert.IsTrue(recommendedEvents.All(e => e.CheckIns.Count < e.MaxCapacity));
        }
    }
}

/*
FilterEventsByCategory_MatchingEvents_ReturnsCorrectEvents()
    Filters events by a specific category
    Checks correct number of events are returned

GetTotalCheckInDays_MultipleCheckIns_CalculatesCorrectly()
    Counts unique check-in days for a user
    Ensures duplicate check-ins on same day are not counted

RecommendEvents_NonFullEvents_ReturnsLimitedEvents()
    Finds events that are not at full capacity
    Limits number of recommended events
    Ensures recommended events have space for more check-ins
*/