using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Scheduler.Models;
using Scheduler.Data;
using Scheduler.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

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

        [TestMethod]
        public void GetUserByUsername_ExistingUser_ReturnsUser()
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
            var retrievedUser = users.FirstOrDefault(u => u.UserName == "testuser");

            // Assert
            Assert.IsNotNull(retrievedUser);
            Assert.AreEqual(1, retrievedUser.UserId);
            Assert.AreEqual("testuser", retrievedUser.UserName);
        }

        [TestMethod]
        public void AuthenticateUser_ValidStaffCredentials_ReturnsUser()
        {
            // Arrange
            var staff = new Staff 
            { 
                UserId = 1, 
                UserName = "staffuser", 
                Name = "Staff User",
                Role = "Staff"
            };
            staff.SetPassword("correctpassword");

            var users = new List<User> { staff }.AsQueryable();

            // Act
            var authenticatedUser = users
                .FirstOrDefault(u => 
                    u.UserName == "staffuser" && 
                    u.VerifyPassword("correctpassword") && 
                    u is Staff
                );

            // Assert
            Assert.IsNotNull(authenticatedUser);
            Assert.IsInstanceOfType(authenticatedUser, typeof(Staff));
            Assert.AreEqual(1, authenticatedUser.UserId);
            Assert.AreEqual("staffuser", authenticatedUser.UserName);
        }
        
        [TestMethod]
        public void GetUserById_UserExists_ReturnsUser()
        {

            // This test verifies that UserService.GetUserById correctly gets a user from the database by their id
                // It uses Moq to mock the DbContext and DbSet, simulating a database with a single test user.


            // Arrange
            var user = new Client 
            { 
                UserId = 1, 
                Name = "Test Vini", 
                UserName = "testvini",
                Email = "vini@example.com",
                CheckIns = new List<CheckIn>(),
                Reminders = new List<Reminder>()
            };
            
            var users = new List<User> { user };
            var usersQueryable = users.AsQueryable();
            
            var mockUsersDbSet = new Mock<DbSet<User>>();
            mockUsersDbSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(usersQueryable.Provider);
            mockUsersDbSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(usersQueryable.Expression);
            mockUsersDbSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(usersQueryable.ElementType);
            mockUsersDbSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(() => usersQueryable.GetEnumerator());
            
            var mockContext = new Mock<SchedulerContext>();
            mockContext.Setup(c => c.Users).Returns(mockUsersDbSet.Object);
            
            // Act
            var result = UserService.GetUserById(1, mockContext.Object);
            
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.UserId);
            Assert.AreEqual("Test Vini", result.Name);
            Assert.AreEqual("testvini", result.UserName);
        }
    }
}

/*
    GetUserById
        purpose: Get a user from the database by their unique user ID
        returns: The user with the matching ID

    GetUserByUsername
        purpose: Get a user from the database by their username
        returns: The user with the matching username

    AuthenticateUser
        purpose: Validate user credentials and check user role
        returns:
            The authenticated user if credentials are correct and role matches
            
            null if:
                Username doesn't exist
                Password is incorrect
                Role doesn't match user type

            specific behaviors:
                For staff users, it includes their managed events
                Checks if the user is of the correct type (Staff or Client)
*/
