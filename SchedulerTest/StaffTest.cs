using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Scheduler;

namespace SchedulerTest;

[TestClass]
public class StaffTest
{
    /*

        CONSTRUCTOR TEST STARTS HERE
    
    */
    [TestMethod]
    public void TestCreateStaff()
    {
        Staff staff = new Staff(1, "testuser", "Test User", "test@example.com", DateTime.Now, "Computer Science");
        
        // Just to verify that it was created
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
        string department = "Computer Science";

        // Act
        Staff staff = new Staff(userId, userName, name, email, dateJoined, department);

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
    public void TestCreateStaff_WithNullUserName_ThrowsArgumentNullException()
    {
        // Arrange
        string userName = null;
        
        // Act and Assert
        Assert.ThrowsException<ArgumentNullException>(() => 
            new Staff(1, userName, "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science"));
    }

    [TestMethod]
    public void TestCreateStaff_WithEmptyEmail_ThrowsArgumentException()
    {
        // Arrange
        string email = "";
        
        // Act and Assert
        Assert.ThrowsException<ArgumentException>(() => 
            new Staff(1, "vini", "Vini Bastos", email, DateTime.Now, "Computer Science"));
    }
    
    [TestMethod]
    public void TestCreateStaff_WithFutureDateJoined_ThrowsArgumentException()
    {
        // Arrange
        DateTime futureDate = DateTime.Now.AddDays(1);
        
        // Act and Assert
        Assert.ThrowsException<ArgumentException>(() => 
            new Staff(1, "vini", "Vini Bastos", "vini@example.com", futureDate, "Computer Science"));
    }

    [TestMethod]
    public void TestCreateStaff_WithEmptyDepartment_ThrowsArgumentException()
    {
        // Arrange
        string department = "";
        
        // Act and Assert
        Assert.ThrowsException<ArgumentException>(() => 
            new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, department));
    }

    /*

        CONSTRUCTOR TEST END HERE
    
    */

    /*

        VIEW EVENTS TEST START HERE
    
    */
        
    /*

        VIEW EVENTS TEST END HERE
    
    */

    /*

        REGISTER FOR EVENTS TEST START HERE
    
    */

    /*

        REGISTER FOR EVENTS TEST END HERE
    
    */

    /*

        MANAGE EVENT TEST STARTS HERE
    
    */

    [TestMethod]
    public void TestManageEvent_UpdateWithEmptyTitle_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        var eventService = new EventService();
        eventService.CreateEvent(1, "Original Event", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), "Room 101", "Seminar", "Computer Science");
        var eventId = 1;
        
        // Mock console input for empty title. Had to do it!!!
        using (StringReader stringReader = new StringReader("\n\n\n\n"))
        {
            Console.SetIn(stringReader);
            
            // Act and Assert
            Assert.ThrowsException<ArgumentException>(() => staff.ManageEvent("update", eventId));
        }
    }    

    [TestMethod]
    public void TestManageEvent_UpdateWithEndTimeBeforeStartTime_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        var eventService = new EventService();
        eventService.CreateEvent(1, "Original Event", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), 
                            "Room 101", "Seminar", "Computer Science");
        
        // Use reflection to access and set private field
        var fieldInfo = typeof(Staff).GetField("_eventService", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        fieldInfo.SetValue(staff, eventService);
        
        // Mock console input with end time before start time
        var futureDate = DateTime.Now.AddDays(1);
        string input = "New Title\nNew Location\nNew Category\n" + 
                    futureDate.ToString("MM/dd/yyyy HH:mm") + "\n" + 
                    futureDate.AddHours(-1).ToString("MM/dd/yyyy HH:mm");
        
        using (StringReader stringReader = new StringReader(input))
        {
            Console.SetIn(stringReader);
            
            // Act and Assert
            Assert.ThrowsException<ArgumentException>(() => staff.ManageEvent("update", 1));
        }
    }

    [TestMethod]
    public void TestManageEvent_UpdateWithPastDate_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        var eventService = new EventService();
        eventService.CreateEvent(1, "Original Event", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), 
                            "Room 101", "Seminar", "Computer Science");
        
        // Use reflection to access and set private field
        var fieldInfo = typeof(Staff).GetField("_eventService", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        fieldInfo.SetValue(staff, eventService);
        
        // Mock console input with past date
        var pastDate = DateTime.Now.AddDays(-1);
        string input = "New Title\nNew Location\nNew Category\n" + 
                    pastDate.ToString("MM/dd/yyyy HH:mm") + "\n" + 
                    pastDate.AddHours(2).ToString("MM/dd/yyyy HH:mm");
        
        using (StringReader stringReader = new StringReader(input))
        {
            Console.SetIn(stringReader);
            
            // Act and Assert
            Assert.ThrowsException<ArgumentException>(() => staff.ManageEvent("update", 1));
        }
    }

    [TestMethod]
    public void TestManageEvent_DeleteNonExistentEvent_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        var nonExistentEventId = 999;
        
        // Act and Assert
        Assert.ThrowsException<ArgumentException>(() => staff.ManageEvent("delete", nonExistentEventId));
    }
    /*

        MANAGE EVENT TEST ENDS HERE
    
    */
    /*

        CREATE EVENT TEST STARTS HERE
    
    */

    [TestMethod]
    public void TestCreateNewEvent_WithEmptyTitle_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        
        // Mock console input with empty title
        using (StringReader stringReader = new StringReader("\nRoom 101\nSeminar\nComputer Science\n01/01/2026 10:00\n01/01/2026 12:00"))
        {
            Console.SetIn(stringReader);
            
            // Act and Assert
            Assert.ThrowsException<ArgumentException>(() => staff.CreateNewEvent());
        }
    }

    [TestMethod]
    public void TestCreateNewEvent_WithEmptyLocation_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        
        // Mock console input with empty location
        using (StringReader stringReader = new StringReader("Test Event\n\nSeminar\nComputer Science\n01/01/2026 10:00\n01/01/2026 12:00"))
        {
            Console.SetIn(stringReader);
            
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => staff.CreateNewEvent());
        }
    }

    [TestMethod]
    public void TestCreateNewEvent_WithEmptyCategory_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        
        // Mock console input with empty category
        using (StringReader stringReader = new StringReader("Test Event\nRoom 101\n\nComputer Science\n01/01/2026 10:00\n01/01/2026 12:00"))
        {
            Console.SetIn(stringReader);
            
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => staff.CreateNewEvent());
        }
    }

    [TestMethod]
    public void TestCreateNewEvent_WithEmptyDepartment_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        
        // Mock console input with empty department
        using (StringReader stringReader = new StringReader("Test Event\nRoom 101\nSeminar\n\n01/01/2026 10:00\n01/01/2026 12:00"))
        {
            Console.SetIn(stringReader);
            
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => staff.CreateNewEvent());
        }
    }


    [TestMethod]
    public void TestCreateNewEvent_WithPastStartDate_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        var pastDate = DateTime.Now.AddDays(-1);
        
        // Mock console input with past date
        string input = "Test Event\nRoom 101\nSeminar\nComputer Science\n" + 
                    pastDate.ToString("MM/dd/yyyy HH:mm") + "\n" + 
                    pastDate.AddHours(2).ToString("MM/dd/yyyy HH:mm");
        
        using (StringReader stringReader = new StringReader(input))
        {
            Console.SetIn(stringReader);
            
            // Act and Assert
            Assert.ThrowsException<ArgumentException>(() => staff.CreateNewEvent());
        }
    }

    [TestMethod]
    public void TestCreateNewEvent_WithEndTimeBeforeStartTime_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "vini", "Vini Bastos", "vini@example.com", DateTime.Now, "Computer Science");
        var futureDate = DateTime.Now.AddDays(1);
        
        // Mock console input with end time before start time
        string input = "Test Event\nRoom 101\nSeminar\nComputer Science\n" + 
                    futureDate.ToString("MM/dd/yyyy HH:mm") + "\n" + 
                    futureDate.AddHours(-1).ToString("MM/dd/yyyy HH:mm");
        
        using (StringReader stringReader = new StringReader(input))
        {
            Console.SetIn(stringReader);
            
            // Act and Assert
            Assert.ThrowsException<ArgumentException>(() => staff.CreateNewEvent());
        }
    }

    /*

        CREATE EVENT TEST ENDS HERE
    
    */
}