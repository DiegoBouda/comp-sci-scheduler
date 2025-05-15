using System;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class OfficeModelTests
    {
        [TestMethod]
        public void Office_Reserve_ReturnsCorrectString()
        {
            // Arrange
            var office = new Office 
            { 
                RoomId = 1, 
                Name = "IT Department Office", 
                Department = Department.IT
            };

            // Act
            var reserveResult = office.Reserve();

            // Assert
            Assert.AreEqual("Office IT Department Office (Department: IT) reserved.", reserveResult);
        }

        [TestMethod]
        public void Office_ToString_ReturnsCorrectFormat()
        {
            // Arrange
            var office = new Office 
            { 
                RoomId = 2, 
                Name = "Finance Department Office", 
                Department = Department.Finance
            };

            // Act
            var stringResult = office.ToString();

            // Assert
            Assert.AreEqual("Finance Department Office (Office, ID: 2)", stringResult);
        }

        [TestMethod]
        public void Office_DepartmentProperty_CanBeSet()
        {
            // Arrange
            var office = new Office();

            // Act
            office.Department = Department.Admission;

            // Assert
            Assert.AreEqual(Department.Admission, office.Department);
        }
    }
}