using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Scheduler;

namespace SchedulerTest;

[TestClass]
public class StaffTest
{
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
    public void TestViewEvents()
    {
        //Test for viewing events
    }   

    [TestMethod]
    public void TestRegisterForEvent()
    {
        //Test for registering for an event
        
    }   

    [TestMethod]
    public void TestManageEvent()
    {
        //Only doing that when we have the database!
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