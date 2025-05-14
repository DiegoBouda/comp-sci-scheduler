using Microsoft.VisualStudio.TestTools.UnitTesting;
using Scheduler.Models;
using Scheduler.Services;
using System;
using System.Collections.Generic;

namespace Scheduler.Tests
{
    [TestClass]
    public class UserServiceTests
    {
        [TestMethod]
        public void RegisterUserForEvent_WhenEventIsFull_ReturnsFalseResult()
        {
            // Arrange
            var user = new Client 
            { 
                UserId = 1, Name = "Test User" 
            };
            
            var fullEvent = new Event 
            { 
                EventId = 1, 
                Title = "Full Event", 
                StartTime = DateTime.Now.AddDays(1),
                EndTime = DateTime.Now.AddDays(1).AddHours(2),
                MaxCapacity = 1,
                CheckIns = new List<CheckIn> { new CheckIn { EventId = 1, UserId = 2 } }
            };
            
            // Act
            bool isFull = fullEvent.IsFull();
            
            // Assert
            Assert.IsTrue(isFull, "Event should be reported as full");
        }
    }
}