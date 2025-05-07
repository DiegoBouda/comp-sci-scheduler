using System;
using System.Collections.Generic;

namespace Scheduler.Models
{
    public class Client : User
    {
        public int ClientId { get; set; }
        public EventCategory? PreferredEventCategory { get; set; } 

        public Client(int userId, string userName, string name, string email, DateTime dateJoined, EventCategory preferredEventCategory)
        {
            if (userId <= 0)
                throw new ArgumentException("User ID must be positive", nameof(userId));
            
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("Username cannot be empty", nameof(userName));
            
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty", nameof(name));
            
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Invalid email format", nameof(email));

            UserId = userId;
            UserName = userName;
            Name = name;
            Email = email;
            DateJoined = dateJoined;
            Role = "Client";
            PreferredEventCategory = preferredEventCategory;
            CheckIns = new List<CheckIn>();
            Reminders = new List<Reminder>();

        }
        public Client() {}
        
        public void UpdateUser(string name, string username, string email, EventCategory? preferredCategory)
        {
            if (!string.IsNullOrWhiteSpace(name)) Name = name;
            if (!string.IsNullOrWhiteSpace(username)) UserName = username;
            if (!string.IsNullOrWhiteSpace(email) && email.Contains("@")) Email = email;
            if (preferredCategory.HasValue) PreferredEventCategory = preferredCategory.Value;
        }

        
    }
}
