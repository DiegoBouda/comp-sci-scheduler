using Microsoft.VisualStudio.TestTools.UnitTesting;
using Scheduler;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SchedulerTest
{
    [TestClass]
    public class IntegrationTests
    {
        [TestMethod]
        public void User_IsAvailable_ChecksTimeSlotConflicts()
        {
            // Arrange
            var startTime = DateTime.Now.AddDays(1);
            var endTime = startTime.AddHours(2);
            
            var user = new Client
            {
                UserId = 1,
                UserName = "testclient",
                Name = "Test Client",
                Email = "client@example.com",
                PreferredEventCategory = EventCategory.Workshop,
                ReservedTimeSlots = new List<TimeSlot>
                {
                    new TimeSlot(startTime.AddMinutes(-30), startTime.AddMinutes(30))
                }
            };
            
            // Act
            bool isAvailable = user.IsAvailable(startTime, endTime);
            
            // Assert
            Assert.IsFalse(isAvailable, "User should not be available when there's a time conflict");
        }
        
        [TestMethod]
        public void Staff_ManagesEvents_CanAccessManagedEvents()
        {
            // Arrange
            var staff = new Staff
            {
                UserId = 1,
                UserName = "staffuser",
                Name = "Staff User",
                Email = "staff@example.com",
                Department = Department.IT,
                ManagedEvents = new List<Event>()
            };
            
            var event1 = new Event
            {
                EventId = 1,
                Title = "Test Event 1",
                StartTime = DateTime.Now.AddDays(1),
                EndTime = DateTime.Now.AddDays(1).AddHours(2),
                Category = EventCategory.Workshop,
                Department = Department.IT
            };
            
            var event2 = new Event
            {
                EventId = 2,
                Title = "Test Event 2",
                StartTime = DateTime.Now.AddDays(2),
                EndTime = DateTime.Now.AddDays(2).AddHours(2),
                Category = EventCategory.Seminar,
                Department = Department.IT
            };
            
            // Act
            staff.ManagedEvents.Add(event1);
            staff.ManagedEvents.Add(event2);
            
            // Assert
            Assert.AreEqual(2, staff.ManagedEvents.Count);
            Assert.IsTrue(staff.ManagedEvents.Any(e => e.Title == "Test Event 1"));
            Assert.IsTrue(staff.ManagedEvents.Any(e => e.Title == "Test Event 2"));
        }
        
        [TestMethod]
        public void Room_ReserveTimeSlot_UpdatesAvailability()
        {
            // Arrange
            var startTime = DateTime.Now.AddDays(1);
            var endTime = startTime.AddHours(2);
            
            var room = new Classroom
            {
                RoomId = 1,
                Name = "Test Classroom",
                Capacity = 30,
                ReservedTimeSlots = new List<TimeSlot>()
            };
            
            // Act
            bool availableBefore = room.IsAvailable(startTime, endTime);
            room.ReserveTimeSlot(new TimeSlot(startTime, endTime));
            bool availableAfter = room.IsAvailable(startTime, endTime);
            
            // Assert
            Assert.IsTrue(availableBefore, "Room should be available before reserving time slot");
            Assert.IsFalse(availableAfter, "Room should not be available after reserving time slot");
        }
        
        [TestMethod]
        public void Client_UpdateUser_ChangesPreferredCategory()
        {
            // Arrange
            var client = new Client
            {
                UserId = 1,
                UserName = "testclient",
                Name = "Test Client",
                Email = "client@example.com",
                PreferredEventCategory = EventCategory.Workshop
            };
            
            // Act
            client.UpdateUser(null, null, null, EventCategory.Seminar);
            
            // Assert
            Assert.AreEqual(EventCategory.Seminar, client.PreferredEventCategory);
            Assert.AreEqual("testclient", client.UserName); // Should remain unchanged
            Assert.AreEqual("Test Client", client.Name); // Should remain unchanged
            Assert.AreEqual("client@example.com", client.Email); // Should remain unchanged
        }
    }
}