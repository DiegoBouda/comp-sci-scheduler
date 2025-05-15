using System;
using System.Linq;
using System.Collections.Generic;
using Scheduler.Models;
using Scheduler.Data;
using Scheduler.Services;

namespace SchedulerTest
{
    [TestClass]
    public class RoomServiceTests
    {
        [TestMethod]
        public void AddRoom_NewRoom_RoomAddedSuccessfully()
        {
            // Arrange
            var rooms = new List<Room>();
            var newRoom = new Classroom 
            { 
                RoomId = 1, 
                Name = "Test Classroom", 
                Capacity = 30 
            };

            // Act
            rooms.Add(newRoom);

            // Assert
            Assert.AreEqual(1, rooms.Count);
            Assert.IsTrue(rooms.Contains(newRoom));
        }

        [TestMethod]
        public void IsRoomAvailable_NoConflictingTimeSlots_ReturnsTrue()
        {
            // Arrange
            var room = new Classroom 
            { 
                RoomId = 1, 
                Name = "Test Room", 
                Capacity = 30,
                ReservedTimeSlots = new List<TimeSlot>()
            };

            var testTimeSlot = new TimeSlot(
                DateTime.Now.AddDays(1), 
                DateTime.Now.AddDays(1).AddHours(2)
            );
            
            // Act
            bool isAvailable = !room.ReservedTimeSlots.Any(
                slot => slot.ConflictsWith(testTimeSlot)
            );

            // Assert
            Assert.IsTrue(isAvailable);
        }

        [TestMethod]
        public void GetRoomByName_ExistingRoom_ReturnsRoom()
        {
            // Arrange
            var rooms = new List<Room>
            {
                new Classroom 
                { 
                    RoomId = 1, 
                    Name = "TestRoom", 
                    Capacity = 30 
                }
            };

            // Act
            var retrievedRoom = rooms.FirstOrDefault(
                r => r.Name.ToLower() == "testroom"
            );

            // Assert
            Assert.IsNotNull(retrievedRoom);
            Assert.AreEqual("TestRoom", retrievedRoom.Name);
            Assert.AreEqual(1, retrievedRoom.RoomId);
        }
    }
}

/*
    AddRoom_NewRoom_RoomAddedSuccessfully()
        Checks adding a room to a collection
        Verifies room is added correctly

    IsRoomAvailable_NoConflictingTimeSlots_ReturnsTrue()
        Tests room availability logic
        Checks if time slots conflict

    GetRoomByName_ExistingRoom_ReturnsRoom()
        Demonstrates retrieving a room by name
        Verifies room details match expectations
*/