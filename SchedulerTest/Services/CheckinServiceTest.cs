using System;
using System.Linq;
using System.Collections.Generic;
using Scheduler.Models;
using Scheduler.Data;
using Scheduler.Services;

namespace SchedulerTest
{
    [TestClass]
    public class CheckInServiceTests
    {
        [TestMethod]
        public void AddCheckIn_NewCheckIn_CheckInCreated()
        {
            // Arrange
            var checkIns = new List<CheckIn>();
            var user = new Client { UserId = 1, Name = "Test Vini" };
            var evt = new Event { EventId = 1, Title = "Test Vini Event" };

            // Act
            var newCheckIn = new CheckIn
            {
                UserId = user.UserId,
                EventId = evt.EventId,
                CheckInTime = DateTime.Now,
                User = user,
                Event = evt
            };
            checkIns.Add(newCheckIn);

            // Assert
            Assert.AreEqual(1, checkIns.Count);
            Assert.AreEqual(user.UserId, newCheckIn.UserId);
            Assert.AreEqual(evt.EventId, newCheckIn.EventId);
        }

        [TestMethod]
        public void RemoveCheckIn_ExistingCheckIn_CheckInRemoved()
        {
            // Arrange
            var checkIns = new List<CheckIn>
            {
                new CheckIn { CheckInId = 1, UserId = 1, EventId = 1 },
                new CheckIn { CheckInId = 2, UserId = 2, EventId = 2 }
            };

            // Act
            checkIns.RemoveAll(ci => ci.CheckInId == 1);

            // Assert
            Assert.AreEqual(1, checkIns.Count);
            Assert.IsFalse(checkIns.Any(ci => ci.CheckInId == 1));
            Assert.IsTrue(checkIns.Any(ci => ci.CheckInId == 2));
        }
    }
}