using System;
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;

namespace Scheduler.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public string Username { get; set; }
        public string HashedPassword { get; private set; } 
        public string Email { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } // Navigation property to User

        public Account(int accountId, int userId, string plainPassword, string username, string email)
        {
            AccountId = accountId;
            Username = username;
            Email = email;
            UserId = userId;
            SetPassword(plainPassword);
        }
        public Account() {}

        public void SetPassword(string plainPassword)
        {
            HashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);
        }

        public bool VerifyPassword(string inputPassword)
        {
            return BCrypt.Net.BCrypt.Verify(inputPassword, HashedPassword);
        }

    }
}