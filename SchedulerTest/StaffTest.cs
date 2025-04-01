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
        string userName = "jsmith";
        string name = "John Smith";
        string email = "jsmith@example.com";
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
        
        // Act & Assert
        Assert.ThrowsException<ArgumentNullException>(() => 
            new Staff(1, userName, "John Smith", "jsmith@example.com", DateTime.Now, "Computer Science"));
    }

    [TestMethod]
    public void TestCreateStaff_WithEmptyEmail_ThrowsArgumentException()
    {
        // Arrange
        string email = "";
        
        // Act & Assert
        Assert.ThrowsException<ArgumentException>(() => 
            new Staff(1, "jsmith", "John Smith", email, DateTime.Now, "Computer Science"));
    }
    
    [TestMethod]
    public void TestCreateStaff_WithFutureDateJoined_ThrowsArgumentException()
    {
        // Arrange
        DateTime futureDate = DateTime.Now.AddDays(1);
        
        // Act & Assert
        Assert.ThrowsException<ArgumentException>(() => 
            new Staff(1, "jsmith", "John Smith", "jsmith@example.com", futureDate, "Computer Science"));
    }

    [TestMethod]
    public void TestCreateStaff_WithEmptyDepartment_ThrowsArgumentException()
    {
        // Arrange
        string department = "";
        
        // Act & Assert
        Assert.ThrowsException<ArgumentException>(() => 
            new Staff(1, "jsmith", "John Smith", "jsmith@example.com", DateTime.Now, department));
    }

    /*

        CONSTRUCTOR TEST END HERE
    
    */

    /*

        MANAGE EVENT TEST STARTS HERE
    
    */

    [TestMethod]
    public void TestManageEvent_UpdateWithEmptyTitle_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "jsmith", "John Smith", "jsmith@example.com", DateTime.Now, "Computer Science");
        var eventService = new EventService();
        eventService.CreateEvent(1, "Original Event", DateTime.Now.AddDays(1), DateTime.Now.AddDays(1).AddHours(2), "Room 101", "Seminar", "Computer Science");
        var eventId = 1;
        
        // Mock console input for empty title. Had to do it!!!
        using (StringReader stringReader = new StringReader("\n\n\n\n"))
        {
            Console.SetIn(stringReader);
            
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => staff.ManageEvent("update", eventId));
        }
    }    

    [TestMethod]
    public void TestManageEvent_UpdateWithEndTimeBeforeStartTime_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "jsmith", "John Smith", "jsmith@example.com", DateTime.Now, "Computer Science");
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
            
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => staff.ManageEvent("update", 1));
        }
    }

    [TestMethod]
    public void TestManageEvent_UpdateWithPastDate_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "jsmith", "John Smith", "jsmith@example.com", DateTime.Now, "Computer Science");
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
            
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() => staff.ManageEvent("update", 1));
        }
    }

    [TestMethod]
    public void TestManageEvent_DeleteNonExistentEvent_ThrowsArgumentException()
    {
        // Arrange
        var staff = new Staff(1, "jsmith", "John Smith", "jsmith@example.com", DateTime.Now, "Computer Science");
        var nonExistentEventId = 999;
        
        // Act & Assert
        Assert.ThrowsException<ArgumentException>(() => staff.ManageEvent("delete", nonExistentEventId));
    }

    [TestMethod]
    public void TestCanManageEvent()
    {
        //Test for checking if a staff member can manage an event
    }      

    [TestMethod]
    public void TestGetManagedEventsForDepartment()
    {
        //Test for getting managed events for a department
    }      
}