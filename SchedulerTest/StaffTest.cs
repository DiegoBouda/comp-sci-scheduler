using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Moq;
using Scheduler;

namespace SchedulerTest
{
    [TestClass]
    public class StaffTest
    {
        private Mock<SchedulerContext> _mockContext;
        private Mock<EventService> _mockEventService;
        
        [TestInitialize]
        public void Setup()
        {
            _mockContext = new Mock<SchedulerContext>();
            _mockEventService = new Mock<EventService>(_mockContext.Object);
        }
        
        /*
            CONSTRUCTOR TEST STARTS HERE
        */
        [TestMethod]
        public void TestCreateStaff()
        {
            // Create a mock EventService
            var eventService = new Mock<EventService>(_mockContext.Object).Object;
            
            // Arrange/Act
            Staff staff = new Staff
            {
                UserId = 1,
                UserName = "testVini",
                Name = "Test Vini",
                Email = "vini@example.com",
                DateJoined = DateTime.Now,
                Department = Department.IT
            };
            
            // Assert
            Assert.IsNotNull(staff);
        }

        [TestMethod]
        public void TestCreateStaff_WithValidParameters_CreatesStaffCorrectly()
        {
            // Arrange
            int userId = 1;
            string userName = "vini";
            string name = "Vini Bastos";
            string email = "vini@example.com";
            DateTime dateJoined = DateTime.Now;
            Department department = Department.IT;
            var eventService = new Mock<EventService>(_mockContext.Object).Object;

            // Act
            Staff staff = new Staff
            {
                UserId = userId,
                UserName = userName,
                Name = name,
                Email = email,
                DateJoined = dateJoined,
                Department = department,
                Role = "Staff"
            };

            // Assert
            Assert.AreEqual(userId, staff.UserId);
            Assert.AreEqual(userName, staff.UserName);
            Assert.AreEqual(name, staff.Name);
            Assert.AreEqual(email, staff.Email);
            Assert.AreEqual(dateJoined, staff.DateJoined);
            Assert.AreEqual("Staff", staff.Role);
            Assert.AreEqual(department, staff.Department);
            Assert.IsNotNull(staff.ManagedEvents);
            Assert.IsNotNull(staff.CheckIns);
        }

        [TestMethod]
        public void TestUpdateUser_WithNullUsername_DoesNotChangeUsername()
        {
            // Arrange
            var staff = new Staff
            {
                UserId = 1,
                UserName = "testVini",
                Name = "Test Vini",
                Email = "vini@example.com",
                DateJoined = DateTime.Now,
                Department = Department.IT
            };
            
            // Act
            staff.UpdateUser(null, null, null, Department.IT);
            
            // Assert
            Assert.AreEqual("testVini", staff.UserName); // Username should remain unchanged
        }

        [TestMethod]
        public void TestUpdateUser_WithEmptyEmail_DoesNotChangeEmail()
        {
            // Arrange
            var staff = new Staff
            {
                UserId = 1,
                UserName = "testVini",
                Name = "Test Vini",
                Email = "vini@example.com",
                DateJoined = DateTime.Now,
                Department = Department.IT
            };
            
            // Act
            staff.UpdateUser(null, null, "", Department.IT);
            
            // Assert
            Assert.AreEqual("vini@example.com", staff.Email); // Email should remain unchanged
        }
        
        [TestMethod]
        public void TestUpdateUser_WithValidData_UpdatesCorrectly()
        {
            // Arrange
            var eventService = new Mock<EventService>(_mockContext.Object).Object;
            var staff = new Staff
            {
                UserId = 1,
                UserName = "testVini",
                Name = "Test Vini",
                Email = "vini@example.com",
                DateJoined = DateTime.Now,
                Department = Department.IT
            };
            
            // Act
            string newName = "New User Name";
            staff.UpdateUser(newName, null, null, Department.Admission);
            
            // Assert
            Assert.AreEqual(newName, staff.Name);
            Assert.AreEqual(Department.Admission, staff.Department);
            // Username and Email should remain unchanged
            Assert.AreEqual("testVini", staff.UserName);
            Assert.AreEqual("vini@example.com", staff.Email);
        }
        
        [TestMethod]
        public void TestUpdateUser_WithValidUsername_UpdatesUsername()
        {
            // Arrange
            var staff = new Staff
            {
                UserId = 1,
                UserName = "oldvininame",
                Name = "Test Vini",
                Email = "vini@example.com",
                DateJoined = DateTime.Now,
                Department = Department.IT
            };
            
            // Act
            staff.UpdateUser(null, "newvininame", null, Department.IT);
            
            // Assert
            Assert.AreEqual("newvininame", staff.UserName);
        }

        [TestMethod]
        public void TestUpdateUser_WithValidEmail_UpdatesEmail()
        {
            // Arrange
            var staff = new Staff
            {
                UserId = 1,
                UserName = "testVini",
                Name = "Test Vini",
                Email = "oldVini@example.com",
                DateJoined = DateTime.Now,
                Department = Department.IT
            };
            
            // Act
            staff.UpdateUser(null, null, "vini@example.com", Department.IT);
            
            // Assert
            Assert.AreEqual("vini@example.com", staff.Email);
        }

        [TestMethod]
        public void TestUpdateUser_WithMultipleProperties_UpdatesAllProvided()
        {
            // Arrange
            var staff = new Staff
            {
                UserId = 1,
                UserName = "oldvini",
                Name = "Old Name",
                Email = "oldVini@example.com",
                DateJoined = DateTime.Now,
                Department = Department.IT
            };
            
            // Act
            staff.UpdateUser("New Name", "newvini", "vini@example.com", Department.Finance);
            
            // Assert
            Assert.AreEqual("New Name", staff.Name);
            Assert.AreEqual("newvini", staff.UserName);
            Assert.AreEqual("vini@example.com", staff.Email);
            Assert.AreEqual(Department.Finance, staff.Department);
        }
    }
}