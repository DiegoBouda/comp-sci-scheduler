/*
using System;
using System.Linq;
using System.Collections.Generic;
using Scheduler.Models;
using Scheduler.Data;
using Scheduler.Services;

namespace SchedulerTest
{
    [TestClass]
    public class StaffServiceTests
    {
        [TestMethod]
        public void AssignManagedEvent_StaffAndEvent_EventAddedToManagedEvents()
        {
            // Arrange
            var staff = new Staff 
            { 
                UserId = 1, 
                Name = "Test Staff",
                ManagedEvents = new List<Event>()
            };

            var evt = new Event 
            { 
                EventId = 1, 
                Title = "Test Event"
            };

            // Act
            staff.ManagedEvents.Add(evt);

            // Assert
            Assert.IsTrue(staff.ManagedEvents.Contains(evt));
            Assert.AreEqual(1, staff.ManagedEvents.Count);
        }

        [TestMethod]
        public void UpdateEvent_ValidEventDetails_EventUpdated()
        {
            // Arrange
            var staff = new Staff 
            { 
                UserId = 1, 
                Name = "Test Staff",
                Department = Department.IT
            };

            var originalEvent = new Event 
            { 
                EventId = 1, 
                Title = "Original Event",
                StartTime = DateTime.Now.AddDays(1),
                EndTime = DateTime.Now.AddDays(1).AddHours(2)
            };

            // Act
            var updatedEvent = new Event
            {
                EventId = originalEvent.EventId,
                Title = "Updated Event", 
                StartTime = DateTime.Now.AddDays(2),
                EndTime = DateTime.Now.AddDays(2).AddHours(3)
            };

            // Assert
            Assert.AreNotEqual(originalEvent.Title, updatedEvent.Title);
            Assert.AreNotEqual(originalEvent.StartTime, updatedEvent.StartTime);
            Assert.AreNotEqual(originalEvent.EndTime, updatedEvent.EndTime);
        }

        [TestMethod]
        public void DeleteEvent_StaffManagedEvent_EventRemovedFromManagedEvents()
        {
            // Arrange
            var evt1 = new Event { EventId = 1, Title = "Event 1" };
            var evt2 = new Event { EventId = 2, Title = "Event 2" };

            var staff = new Staff 
            { 
                UserId = 1, 
                Name = "Test Staff",
                ManagedEvents = new List<Event> { evt1, evt2 }
            };

            // Act
            staff.ManagedEvents.RemoveAll(e => e.EventId == 1);

            // Assert
            Assert.AreEqual(1, staff.ManagedEvents.Count); // check if its equal to one
            Assert.IsFalse(staff.ManagedEvents.Any(e => e.EventId == 1)); // to confirm if event is deleted
            Assert.IsTrue(staff.ManagedEvents.Any(e => e.EventId == 2));
        }
    }
}
/*
    AssignManagedEvent_StaffAndEvent_EventAddedToManagedEvents()
        Checks if an event can be added to a staff's managed events list
        Verifies the event is added and the list count goes up

    UpdateEvent_ValidEventDetails_EventUpdated()
        Creates 2 new events; original and one with updated details
        Compares original and updated event to confirm differences

    DeleteEvent_StaffManagedEvent_EventRemovedFromManagedEvents()
        Shows removing an event from a staff's managed events list
        Verifies the list count decreases
        Confirms the specific event is removed while others remain
*/