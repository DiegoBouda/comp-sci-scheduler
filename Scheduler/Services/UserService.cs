using System;
using System.Collections.Generic;
using System.Linq;
using Scheduler.Data;
using Scheduler.Models;
using Microsoft.EntityFrameworkCore;


namespace Scheduler.Services
{
    public class UserService
    {
        public UserService(){}
        public static void ViewEventsForUser(SchedulerContext context)
        {
            var events = EventService.GetAllEvents(context);
            foreach (var evt in events)
            {
                Console.WriteLine(evt);
            }
        }

        public static void ViewEventsByCategory(EventCategory category, SchedulerContext context)
        {
            var events = EventService.FilterEventsByCategory(category, context);
            foreach (var evt in events)
            {
                Console.WriteLine(evt);
            }
        }
        public static void ViewAvailableEventsForUser(User user, SchedulerContext context)
        {
            var events = EventService.GetAllEvents(context)
                .Where(e => !e.IsFull() && user.IsAvailable(e.StartTime, e.EndTime))
                .ToList();

            foreach (var evt in events)
            {
                Console.WriteLine(evt);
            }
        }




        public static void RegisterUserForEvent(User user, Event evt, SchedulerContext context)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user), "User cannot be null");

            if (evt == null)
                throw new ArgumentNullException(nameof(evt), "Event cannot be null");

            if (evt.StartTime < DateTime.Now)
                throw new InvalidOperationException("Cannot register for past events.");

            var timeSlot = new TimeSlot(evt.StartTime, evt.EndTime);

            if (!user.IsAvailable(evt.StartTime, evt.EndTime))
            {
                Console.WriteLine("User is not available during the event time.");
                return;
            }

            try
            {
                CheckInService.AddCheckIn(evt, user, context);
                user.ReserveTimeSlot(timeSlot);

                ReminderService.CreateDefaultReminderForEvent(evt, user, context);

                Console.WriteLine($"Successfully registered {user.UserName} for event: {evt.Title}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to register: {ex.Message}");
            }
        }

        


        public static User GetUserById(int userId, SchedulerContext context)
        {
            return context.Users
                .Include(u => u.CheckIns)
                .Include(u => u.Reminders)
                .FirstOrDefault(u => u.UserId == userId);
        }


        public static User GetUserByUsername(string username, SchedulerContext context)
        {
            return context.Users
                .Include(u => u.CheckIns)
                .Include(u => u.Reminders)
                .FirstOrDefault(u => u.UserName == username);
        }


        public static void DeleteUser(User user, SchedulerContext context)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null");
            }
            
            context.Users.Remove(user);
            context.SaveChanges();
        }

        public static List<User> GetAllUsers(SchedulerContext context)
        {
            return context.Users.ToList();
        }

        public static List<CheckIn> GetCheckInsForMonth(int userId, DateTime month, SchedulerContext context)
        {
            return context.CheckIns
                .Where(ci => ci.UserId == userId &&
                             ci.CheckInTime.Month == month.Month &&
                             ci.CheckInTime.Year == month.Year)
                .ToList();
        }
        public static void UpdateUser(User user, SchedulerContext context)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
            
            context.Users.Update(user);
            context.SaveChanges();
        }


        public static void AddUser(User user, SchedulerContext context)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null");
            }

            context.Users.Add(user);
            context.SaveChanges();
        }

        public static User AuthenticateUser(string username, string password, string role, SchedulerContext context)
        {
            var account = context.Accounts.FirstOrDefault(a => a.Username == username);
            if (account == null || !account.VerifyPassword(password)) return null;

            return role.ToLower() switch
            {
                "staff" => context.Users
                    .OfType<Staff>()
                    .Include(s => s.ManagedEvents)
                    .FirstOrDefault(u => u.UserId == account.UserId),
                "client" => context.Users
                    .OfType<Client>()
                    .FirstOrDefault(u => u.UserId == account.UserId),
                _ => null
            };
        }


        public static string RegisterStaff(string name, string username, string email, string departmentInput, string password, SchedulerContext context)
        {
            if (!Enum.TryParse(departmentInput, true, out Department department))
                return "Invalid department. Registration failed.";

            var account = new Account(context.Accounts.Count() + 1, 0, password, username, email);
            context.Accounts.Add(account);
            context.SaveChanges();

            var staff = new Staff
            {
                Name = name,
                UserName = username,
                Email = email,
                Department = department,
                AccountId = account.AccountId
            };

            context.Users.Add(staff);
            context.SaveChanges();

            account.UserId = staff.UserId;
            context.SaveChanges();

            return $"Registration Successful! Your ID is: {staff.UserId}";
        }

        public static string RegisterClient(string name, string username, string email, string categoryInput, string password, SchedulerContext context)
        {
            if (!Enum.TryParse(categoryInput, true, out EventCategory preferredCategory))
                return "Invalid event category. Registration failed.";

            var account = new Account(context.Accounts.Count() + 1, 0, password, username, email);
            context.Accounts.Add(account);
            context.SaveChanges();

            var client = new Client
            {
                Name = name,
                UserName = username,
                Email = email,
                PreferredEventCategory = preferredCategory,
                AccountId = account.AccountId
            };

            context.Users.Add(client);
            context.SaveChanges();

            account.UserId = client.UserId;
            context.SaveChanges();

            return $"Registration Successful! Your ID is: {client.UserId}";
        }
        public static void DeleteAccount(User user, SchedulerContext context)
        {
            try
            {
                var account = context.Accounts.FirstOrDefault(a => a.UserId == user.UserId);
                if (account != null)
                {
                    context.Accounts.Remove(account);
                }

                context.Users.Remove(user);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting account: {ex.Message}");
            }
        }





    }
}