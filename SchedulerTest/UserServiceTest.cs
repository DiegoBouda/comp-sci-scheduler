using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Scheduler;

namespace SchedulerTest
{
    [TestClass]
    public class UserServiceTest
    {
        private Mock<DbSet<User>> GetQueryableMockDbSet(List<User> sourceList)
        {
            var queryable = sourceList.AsQueryable();
            var mockSet = new Mock<DbSet<User>>();
            mockSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(queryable.Provider);
            mockSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(queryable.Expression);
            mockSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            mockSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());
            return mockSet;
        }

        private UserService GetServiceWithMocks(Mock<DbSet<User>> mockSet)
        {
            var mockContext = new Mock<SchedulerContext>();
            mockContext.Setup(c => c.Users).Returns(mockSet.Object);

            var mockEventService = new Mock<EventService>(mockContext.Object);
            var mockCheckInService = new Mock<CheckInService>(mockContext.Object);
            var mockReminderService = new Mock<ReminderService>(mockContext.Object);

            return new UserService(mockContext.Object, mockEventService.Object, mockCheckInService.Object, mockReminderService.Object);
        }

        [TestMethod]
        public void GetUserById_ReturnsCorrectUser()
        {
            var users = new List<User>
            {
                new Staff(1, "testuser", "Test User", "test@email.com", DateTime.Now, Department.IT)
            };
            var mockSet = GetQueryableMockDbSet(users);
            mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns<object[]>(ids => users.FirstOrDefault(u => u.UserId == (int)ids[0]));

            var service = GetServiceWithMocks(mockSet);
            var result = service.GetUserById(1);

            Assert.IsNotNull(result);
            Assert.AreEqual("testuser", result.UserName);
        }

        [TestMethod]
        public void GetUserById_UserDoesNotExist_ReturnsNull()
        {
            var users = new List<User>();
            var mockSet = GetQueryableMockDbSet(users);
            mockSet.Setup(m => m.Find(It.IsAny<object[]>())).Returns<object[]>(ids => null);

            var service = GetServiceWithMocks(mockSet);
            var result = service.GetUserById(99);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void GetUserByUsername_ReturnsCorrectUser()
        {
            var users = new List<User>
            {
                new Staff(1, "testuser1", "Test User 1", "test1@email.com", DateTime.Now, Department.IT),
                new Staff(2, "testuser2", "Test User 2", "test2@email.com", DateTime.Now, Department.IT)
            };
            var mockSet = GetQueryableMockDbSet(users);

            var service = GetServiceWithMocks(mockSet);
            var result = service.GetUserByUsername("testuser1");

            Assert.IsNotNull(result);
            Assert.AreEqual("testuser1", result.UserName);
        }

        [TestMethod]
        public void GetUserByUsername_NonExistentUsername_ReturnsNull()
        {
            var users = new List<User>
            {
                new Staff(1, "user1", "User 1", "user1@email.com", DateTime.Now, Department.IT)
            };
            var mockSet = GetQueryableMockDbSet(users);

            var service = GetServiceWithMocks(mockSet);
            var result = service.GetUserByUsername("nonexistent");

            Assert.IsNull(result);
        }

        [TestMethod]
        public void GetUserByUsername_NullUsername_ReturnsNull()
        {
            var users = new List<User>();
            var mockSet = GetQueryableMockDbSet(users);

            var service = GetServiceWithMocks(mockSet);
            var result = service.GetUserByUsername(null);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void GetAllUsers_ReturnsAllUsers()
        {
            var users = new List<User>
            {
                new Staff(1, "user1", "User 1", "user1@email.com", DateTime.Now, Department.IT),
                new Staff(2, "user2", "User 2", "user2@email.com", DateTime.Now, Department.IT),
                new Staff(3, "user3", "User 3", "user3@email.com", DateTime.Now, Department.IT)
            };
            var mockSet = GetQueryableMockDbSet(users);

            var service = GetServiceWithMocks(mockSet);
            var result = service.GetAllUsers();

            Assert.AreEqual(3, result.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void DeleteUser_NullUser_ThrowsException()
        {
            var mockSet = new Mock<DbSet<User>>();
            var mockContext = new Mock<SchedulerContext>();
            mockContext.Setup(c => c.Users).Returns(mockSet.Object);
            mockContext.Setup(m => m.SaveChanges()).Returns(1);

            var mockEventService = new Mock<EventService>(mockContext.Object);
            var mockCheckInService = new Mock<CheckInService>(mockContext.Object);
            var mockReminderService = new Mock<ReminderService>(mockContext.Object);

            var service = new UserService(mockContext.Object, mockEventService.Object, mockCheckInService.Object, mockReminderService.Object);
            service.DeleteUser(null);
        }

        [TestMethod]
        public void DeleteUser_RemovesUser()
        {
            var mockSet = new Mock<DbSet<User>>();
            var mockContext = new Mock<SchedulerContext>();
            mockContext.Setup(c => c.Users).Returns(mockSet.Object);
            mockContext.Setup(m => m.SaveChanges()).Returns(1);

            var mockEventService = new Mock<EventService>(mockContext.Object);
            var mockCheckInService = new Mock<CheckInService>(mockContext.Object);
            var mockReminderService = new Mock<ReminderService>(mockContext.Object);

            var service = new UserService(mockContext.Object, mockEventService.Object, mockCheckInService.Object, mockReminderService.Object);

            var user = new Staff(1, "deleteuser", "Delete User", "delete@email.com", DateTime.Now, Department.IT);
            service.DeleteUser(user);

            mockSet.Verify(m => m.Remove(It.IsAny<User>()), Times.Once());
            mockContext.Verify(m => m.SaveChanges(), Times.Once());
        }
    }
}