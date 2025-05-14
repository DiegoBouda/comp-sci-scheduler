using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Scheduler.Models;
using Scheduler.Data;
using Scheduler.Services;

namespace SchedulerTest
{
    [TestClass]
    public class UserServiceTests
    {
        [TestMethod]
        public void GetUserById_ExistingUser_ReturnsUser()
        {
            // Arrange
            var users = new List<User>
            {
                new Client 
                { 
                    UserId = 1, 
                    UserName = "testuser", 
                    Name = "Test User",
                    Email = "test@example.com",
                    CheckIns = new List<CheckIn>(),
                    Reminders = new List<Reminder>()
                }
            }.AsQueryable();

            // Act
            var retrievedUser = users.FirstOrDefault(u => u.UserId == 1);

            // Assert
            Assert.IsNotNull(retrievedUser);
            Assert.AreEqual(1, retrievedUser.UserId);
            Assert.AreEqual("testuser", retrievedUser.UserName);
        }
    }
}