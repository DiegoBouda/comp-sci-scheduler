using System;
using System.Collections.Generic;
using System.Linq;

namespace Scheduler
{
    public class Staff : User
    {
        public int StaffId { get; set; }
        public Department Department { get; set; }
        public List<Event> ManagedEvents { get; set; } = new();
    

        public Staff(int userId, string userName, string name, string email, DateTime dateJoined, Department department)
        {
            //Constructor Validation
            if (string.IsNullOrEmpty(userName))
            {
                throw new ArgumentNullException(nameof(userName));
            }
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("Email cannot be empty", nameof(email));
            }

            if (dateJoined > DateTime.Now)
            {
                throw new ArgumentException("Join date cannot be in the future", nameof(dateJoined));
            }
            
            UserId = userId;
            UserName = userName;
            Name = name;
            Email = email;
            DateJoined = dateJoined;
            Role = "Staff";
            Department = department;
            ManagedEvents = new List<Event>();
            CheckIns = new List<CheckIn>();
            Reminders = new List<Reminder>();
        }
        public Staff() {}
                

        public void UpdateUser(string name, string username, string email, Department department)
        {
            if (!string.IsNullOrWhiteSpace(name)) Name = name;
            if (!string.IsNullOrWhiteSpace(username)) UserName = username;
            if (!string.IsNullOrWhiteSpace(email) && email.Contains("@")) Email = email;
            Department = department;
        }


    }
}
