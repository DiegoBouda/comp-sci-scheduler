using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Scheduler;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SchedulerTest
{
    [TestClass]
    public class RoomTimeSlotTests
    {
        private Mock<SchedulerContext> _mockContext;
        private Mock<DbSet<Room>> _mockRoomDbSet;
        private RoomService _roomService;
        
        [TestInitialize]
        public void Setup()
        {
            // Setup mock context and DbSet
            _mockContext = new Mock<SchedulerContext>();
            _mockRoomDbSet = new Mock<DbSet<Room>>();
            _mockContext.Setup(c => c.Rooms).Returns(_mockRoomDbSet.Object);
            
            // Create room service with mocked context
            _roomService = new RoomService(_mockContext.Object);
        }
        
        [TestMethod]
        public void Room_IsAvailable_ReturnsTrueWhenNoOverlappingTimeSlots()
        {
            // Arrange
            var classroom = new Classroom 
            { 
                RoomId = 1, 
                Name = "Test Room", 
                Capacity = 30,
                ReservedTimeSlots = new List<TimeSlot>
                {
                    new TimeSlot(DateTime.Now.AddHours(-3), DateTime.Now.AddHours(-2)),
                    new TimeSlot(DateTime.Now.AddHours(2), DateTime.Now.AddHours(3))
                }
            };
            
            // Act
            var result = classroom.IsAvailable(DateTime.Now, DateTime.Now.AddHours(1));
            
            // Assert
            Assert.IsTrue(result);
        }
        
        [TestMethod]
        public void Room_IsAvailable_ReturnsFalseWhenOverlappingTimeSlots()
        {
            // Arrange
            var startTime = DateTime.Now;
            var endTime = startTime.AddHours(2);
            
            var office = new Office 
            { 
                RoomId = 2, 
                Name = "Test Office",
                ReservedTimeSlots = new List<TimeSlot>
                {
                    new TimeSlot(startTime.AddMinutes(30), startTime.AddMinutes(90))
                }
            };
            
            // Act
            var result = office.IsAvailable(startTime, endTime);
            
            // Assert
            Assert.IsFalse(result);
        }
        
        [TestMethod]
        public void TimeSlot_ConflictsWith_ReturnsTrueWhenTimeRangesOverlap()
        {
            // Arrange
            var timeSlot1 = new TimeSlot(DateTime.Now, DateTime.Now.AddHours(2));
            var timeSlot2 = new TimeSlot(DateTime.Now.AddHours(1), DateTime.Now.AddHours(3));
            
            // Act
            var result = timeSlot1.ConflictsWith(timeSlot2);
            
            // Assert
            Assert.IsTrue(result);
        }
        
        [TestMethod]
        public void TimeSlot_ConflictsWith_ReturnsFalseWhenTimeRangesDontOverlap()
        {
            // Arrange
            var timeSlot1 = new TimeSlot(DateTime.Now, DateTime.Now.AddHours(1));
            var timeSlot2 = new TimeSlot(DateTime.Now.AddHours(2), DateTime.Now.AddHours(3));
            
            // Act
            var result = timeSlot1.ConflictsWith(timeSlot2);
            
            // Assert
            Assert.IsFalse(result);
        }
        
        [TestMethod]
        public void RoomService_GetRoomByName_ReturnsCorrectRoom()
        {
            // Arrange
            var roomName = "Test Classroom";
            var room = new Classroom 
            { 
                RoomId = 1,
                Name = roomName, 
                Capacity = 30 
            };
            
            // Setup mock for GetRoomByName
            var rooms = new List<Room> { room }.AsQueryable();
            
            var mockRoomSet = new Mock<DbSet<Room>>();
            mockRoomSet.As<IQueryable<Room>>().Setup(m => m.Provider).Returns(rooms.Provider);
            mockRoomSet.As<IQueryable<Room>>().Setup(m => m.Expression).Returns(rooms.Expression);
            mockRoomSet.As<IQueryable<Room>>().Setup(m => m.ElementType).Returns(rooms.ElementType);
            mockRoomSet.As<IQueryable<Room>>().Setup(m => m.GetEnumerator()).Returns(rooms.GetEnumerator());
            
            _mockContext.Setup(c => c.Rooms).Returns(mockRoomSet.Object);
            
            // Act
            var result = _roomService.GetRoomByName(roomName);
            
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(roomName, result.Name);
        }
    }
}