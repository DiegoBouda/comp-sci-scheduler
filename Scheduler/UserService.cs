using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;


namespace Scheduler
{
    public class UserService
    {
        private readonly SchedulerContext _context;
        private readonly EventService _eventService;
        private readonly CheckInService _checkInService;
        private readonly ReminderService _reminderService;
        public UserService(SchedulerContext context, EventService eventService, CheckInService checkInService, ReminderService reminderService) 
        {
            _context = context;
            _eventService = eventService;
            _checkInService = checkInService;
            _reminderService = reminderService;
        }
        public void ViewEventsForUser()
        {
            var events = _eventService.GetAllEvents();
            foreach (var evt in events)
            {
                Console.WriteLine(evt);
            }
        }

        public void ViewEventsByCategory(EventCategory category)
        {
            var events = _eventService.FilterEventsByCategory(category);
            foreach (var evt in events)
            {
                Console.WriteLine(evt);
            }
        }
        public void ViewAvailableEventsForUser(User user)
        {
            var events = _eventService.GetAllEvents()
                .Where(e => !e.IsFull() && user.IsAvailable(e.StartTime, e.EndTime))
                .ToList();

            foreach (var evt in events)
            {
                Console.WriteLine(evt);
            }
        }




        public void RegisterUserForEvent(User user, Event evt)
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
                _checkInService.AddCheckIn(evt, user);
                user.ReserveTimeSlot(timeSlot);

                _reminderService.CreateDefaultReminderForEvent(evt, user);

                Console.WriteLine($"Successfully registered {user.UserName} for event: {evt.Title}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to register: {ex.Message}");
            }
        }

        
        


        public User GetUserById(int userId)
        {
            return _context.Users
                .Include(u => u.CheckIns)
                .Include(u => u.Reminders)
                .FirstOrDefault(u => u.UserId == userId);
        }


        public User GetUserByUsername(string username)
        {
            return _context.Users
                .Include(u => u.CheckIns)
                .Include(u => u.Reminders)
                .FirstOrDefault(u => u.UserName == username);
        }


        public void DeleteUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null");
            }
            
            _context.Users.Remove(user);
            _context.SaveChanges();
        }

        public List<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        public List<CheckIn> GetCheckInsForMonth(int userId, DateTime month)
        {
            return _context.CheckIns
                .Where(ci => ci.UserId == userId &&
                             ci.CheckInTime.Month == month.Month &&
                             ci.CheckInTime.Year == month.Year)
                .ToList();
        }
        public void UpdateUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
            
            _context.Users.Update(user);
            _context.SaveChanges();
        }


        public void AddUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null");
            }

            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public User AuthenticateUser(string username, string password, string role)
        {
            var account = _context.Accounts.FirstOrDefault(a => a.Username == username);
            if (account == null || !account.VerifyPassword(password)) return null;

            return role.ToLower() switch
            {
                "staff" => _context.Users
                    .OfType<Staff>()
                    .Include(s => s.ManagedEvents)
                    .FirstOrDefault(u => u.UserId == account.UserId),
                "client" => _context.Users
                    .OfType<Client>()
                    .FirstOrDefault(u => u.UserId == account.UserId),
                _ => null
            };
        }


        public string RegisterStaff(string name, string username, string email, string departmentInput, string password)
        {
            if (!Enum.TryParse(departmentInput, true, out Department department))
                return "Invalid department. Registration failed.";

            var account = new Account(_context.Accounts.Count() + 1, 0, password, username, email);
            _context.Accounts.Add(account);
            _context.SaveChanges();

            var staff = new Staff
            {
                Name = name,
                UserName = username,
                Email = email,
                Department = department,
                AccountId = account.AccountId
            };

            _context.Users.Add(staff);
            _context.SaveChanges();

            account.UserId = staff.UserId;
            _context.SaveChanges();

            return $"Registration Successful! Your ID is: {staff.UserId}";
        }

        public string RegisterClient(string name, string username, string email, string categoryInput, string password)
        {
            if (!Enum.TryParse(categoryInput, true, out EventCategory preferredCategory))
                return "Invalid event category. Registration failed.";

            var account = new Account(_context.Accounts.Count() + 1, 0, password, username, email);
            _context.Accounts.Add(account);
            _context.SaveChanges();

            var client = new Client
            {
                Name = name,
                UserName = username,
                Email = email,
                PreferredEventCategory = preferredCategory,
                AccountId = account.AccountId
            };

            _context.Users.Add(client);
            _context.SaveChanges();

            account.UserId = client.UserId;
            _context.SaveChanges();

            return $"Registration Successful! Your ID is: {client.UserId}";
        }
        public void DeleteAccount(User user)
        {
            try
            {
                var account = _context.Accounts.FirstOrDefault(a => a.UserId == user.UserId);
                if (account != null)
                {
                    _context.Accounts.Remove(account);
                }

                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting account: {ex.Message}");
            }
        }





    }
}