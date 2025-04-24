using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Scheduler;
using Moq;

namespace SchedulerTest
{
    [TestClass]
    public class EventServiceTest
    {
        [TestMethod]
        public void TestAddEvent(){
            var mockSet = new Mock<DbSet<Event>>();
            var mockContext = new Mock<SchedulerContext>();
            

            mockContext.Setup(e => e.Events).Returns(mockSet.Object);

            var eventService = new EventService(mockContext.Object);
            Room office = new Office(1, "name", "name");

            eventService.CreateEvent(
                "title", 
                DateTime.Now.AddMinutes(10), 
                DateTime.Now.AddMinutes(50), 
                office, 
                EventCategory.Meeting,
                Department.IT);
                
            mockSet.Verify(e => e.Add(It.IsAny<Event>()), Times.Once());
            mockContext.Verify(s => s.SaveChanges(), Times.Once());
        }
        [TestMethod]
        public void TestUpdateEvent()
        {
            var mockSet = new Mock<DbSet<Event>>();
            var mockContext = new Mock<SchedulerContext>();
            var room = new Office(1, "room", "name");
            var evt = new Event
            {
                EventId = 1,
                Title = "Old",
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1),
                Location = room,
                RoomId = room.RoomId,
                Category = EventCategory.Meeting,
                Department = Department.IT
            };
            mockContext.Setup(e => e.Events).Returns(mockSet.Object);
            var service = new EventService(mockContext.Object);
            service.UpdateEvent(evt, "New", DateTime.Now.AddHours(2), DateTime.Now.AddHours(3), room, EventCategory.Workshop, Department.IT);
            mockContext.Verify(s => s.SaveChanges(), Times.Once());
        }

        [TestMethod]
        public void TestFilterEventsByCategory()
        {
            var data = new List<Event>
            {
                new Event { EventId = 1, Category = EventCategory.Meeting },
                new Event { EventId = 2, Category = EventCategory.Workshop },
                new Event { EventId = 3, Category = EventCategory.Meeting },
            }.AsQueryable();

            var mockSet = new Mock<DbSet<Event>>();
            mockSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(data.Provider);
            mockSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
            var mockContext = new Mock<SchedulerContext>();
            mockContext.Setup(c => c.Events).Returns(mockSet.Object);

            var service = new EventService(mockContext.Object);
            var result = service.FilterEventsByCategory(EventCategory.Meeting);
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.All(e => e.Category == EventCategory.Meeting));
        }
        //Reminder&Checkin related method to be tested







        

    }
}