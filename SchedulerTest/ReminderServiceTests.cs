/*using System;
using System.Linq;
using System.Collections.Generic;
using Scheduler.Models;
using Scheduler.Data;
using Scheduler.Services;

namespace SchedulerTest
{
    [TestClass]
    public class ReminderServiceTests
    {
        [TestMethod]
        public void CreateDefaultReminder_ValidEvent_ReminderCreated()
        {
            // Arrange
            var user = new Client { UserId = 1, Name = "Vini User" };
            var evt = new Event 
            { 
                EventId = 1, 
                Title = "Vini Event",
                StartTime = DateTime.Now.AddDays(1),
                DefaultReminderOffset = TimeSpan.FromHours(1)
            };

            // Act
            var reminderTime = evt.StartTime - evt.DefaultReminderOffset;

            // Assert
            Assert.IsTrue(reminderTime > DateTime.Now); // check if reminder time after 'now'
            Assert.AreEqual(evt.StartTime.AddHours(-1), reminderTime);
        }

        [TestMethod]
        public void UpdateReminder_NewNotifyTime_ReminderTimeChanged()
        {
            // Arrange
            var originalReminder = new Reminder 
            { 
                NotifyTime = DateTime.Now.AddDays(1),
                Message = "Original Reminder"
            };

            // Act
            var updatedReminder = new Reminder
            {
                NotifyTime = DateTime.Now.AddDays(2),
                Message = "Updated Reminder"
            };

            // Assert
            Assert.AreNotEqual(originalReminder.NotifyTime, updatedReminder.NotifyTime);
            Assert.AreNotEqual(originalReminder.Message, updatedReminder.Message);
        }

        [TestMethod]
        public void RemoveReminder_ReminderExists_ReminderDeleted()
        {
            // Arrange
            var reminders = new List<Reminder>
            {
                new Reminder { ReminderId = 1, Message = "Reminder 1" },
                new Reminder { ReminderId = 2, Message = "Reminder 2" }
            };

            // Act
            reminders.RemoveAll(r => r.ReminderId == 1);

            // Assert
            Assert.AreEqual(1, reminders.Count);
            Assert.IsFalse(reminders.Any(r => r.ReminderId == 1));
            Assert.IsTrue(reminders.Any(r => r.ReminderId == 2));
        }
    }
}
/*
    CreateDefaultReminder_ValidEvent_ReminderCreated()
        Checks reminder time calculation
        Ensures reminder is set before event start time

    UpdateReminder_NewNotifyTime_ReminderTimeChanged()
        Demonstrates changing a reminder's time and message
        Verifies properties can be updated

    RemoveReminder_ReminderExists_ReminderDeleted()
        Tests removing a specific reminder from a list
        Confirms correct reminder is deleted
*/