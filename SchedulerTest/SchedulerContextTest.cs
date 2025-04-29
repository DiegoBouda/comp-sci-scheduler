// using Microsoft.EntityFrameworkCore;
// using Microsoft.VisualStudio.TestTools.UnitTesting;
// using Scheduler;
// using System;
// using System.Linq;

// namespace SchedulerTests
// {
//     [TestClass]
//     public class SchedulerContextTests
//     {
//         private SchedulerContext GetInMemoryContext()
//         {
//             var options = new DbContextOptionsBuilder<SchedulerContext>()
//                 .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) 
//                 .Options;
//             return new SchedulerContext(options);
//         }

//         [TestMethod]
//         public void CanInsertUserIntoDatabase()
//         {
//             using var context = GetInMemoryContext();
//             var user = new Staff(1, "testuser", "Test User", "test@email.com", DateTime.Now, Department.IT);
//             context.Users.Add(user);
//             context.SaveChanges();

//             var retrieved = context.Users.FirstOrDefault(u => u.UserName == "testuser");
//             Assert.IsNotNull(retrieved);
//             Assert.AreEqual("testuser", retrieved.UserName);
//         }

//         [TestMethod]
//         public void CanInsertRoomAndAssignToEvent()
//         {
//             using var context = GetInMemoryContext();
//             var room = new Classroom { RoomId = 1, Name = "Room 101" };
//             var evt = new Event { EventId = 1, Title = "Test Event", Room = room };

//             context.Rooms.Add(room);
//             context.Events.Add(evt);
//             context.SaveChanges();

//             var savedEvent = context.Events.Include(e => e.Room).FirstOrDefault();
//             Assert.IsNotNull(savedEvent);
//             Assert.AreEqual("Room 101", savedEvent.Room.Name);
//         }

//         [TestMethod]
//         public void UserRoleDiscriminatorWorks()
//         {
//             using var context = GetInMemoryContext();
//             context.Users.Add(new Staff(1, "staff1", "Staff 1", "s1@email.com", DateTime.Now, Department.IT));
//             context.Users.Add(new Client { UserId = 2, UserName = "client1", Name = "Client 1", Email = "c1@email.com", DateJoined = DateTime.Now });
//             context.SaveChanges();

//             var staff = context.Users.OfType<Staff>().FirstOrDefault();
//             var client = context.Users.OfType<Client>().FirstOrDefault();

//             Assert.IsNotNull(staff);
//             Assert.IsNotNull(client);
//             Assert.AreEqual("Staff 1", staff.Name);
//             Assert.AreEqual("Client 1", client.Name);
//         }

//         [TestMethod]
//         public void RoomNameIsUnique()
//         {
//             using var context = GetInMemoryContext();
//             context.Rooms.Add(new Office { RoomId = 1, Name = "Office A" });
//             context.SaveChanges();

//             context.Rooms.Add(new Office { RoomId = 2, Name = "Office A" });

//             try
//             {
//                 context.SaveChanges();
//                 Assert.Fail("Expected an exception due to duplicate Room.Name");
//             }
//             catch (DbUpdateException)
//             {
//                 // Expected
//                 Assert.IsTrue(true);
//             }
//         }
//     }
// }