using System;
using System.Collections.Generic;

namespace Scheduler
{
    public class Program
    {
        private static List<User> _users = new List<User>();
        private static User _currentUser;

        public static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Hello User!");
                Console.WriteLine("Welcome To The Comp Sci Scheduling!");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("3. Exit");
                Console.WriteLine("Enter Your Choice: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        if (Login())
                        {
                            ShowUserMenu();
                        }
                        break;
                    case 2:
                        Register();
                        break;
                    case 3:
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }
            }
        }

        private static bool Login()
        {
            Console.WriteLine("1. Login As Staff");
            Console.WriteLine("2. Login As Client");
            Console.WriteLine("3. Exit");
            Console.WriteLine("Enter Your Choice: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter Your Staff ID: ");
                    string staffId = Console.ReadLine();
                    Console.WriteLine("Enter Your Password: ");
                    string password = Console.ReadLine();
                    foreach (User user in _users)
                    {
                        if (user is Staff && user.UserId.ToString() == staffId && user.Password == password)
                        {
                            _currentUser = user;
                            Console.WriteLine("Login Successful!");
                            return true;
                        }
                    }
                    Console.WriteLine("Invalid Credentials!");
                    return false;

                case 2:
                    Console.WriteLine("Enter Your Client ID: ");
                    string clientId = Console.ReadLine();
                    Console.WriteLine("Enter Your Password: ");
                    password = Console.ReadLine();
                    foreach (User user in _users)
                    {
                        if (user is Client && user.UserId.ToString() == clientId && user.Password == password)
                        {
                            _currentUser = user;
                            Console.WriteLine("Login Successful!");
                            return true;
                        }
                    }
                    Console.WriteLine("Invalid Credentials!");
                    return false;

                case 3:
                    Console.WriteLine("Exiting...");
                    return false;
                default:
                    Console.WriteLine("Invalid Choice!");
                    return false;
            }
        }

        private static void ShowUserMenu()
        {
            while (true)
            {
                if (_currentUser is Staff staff)
                {
                    Console.WriteLine("\nStaff Menu:");
                    Console.WriteLine("1. View Events");
                    Console.WriteLine("2. Register for Event");
                    Console.WriteLine("3. Create Event");
                    Console.WriteLine("4. Update Event");
                    Console.WriteLine("5. Delete Event");
                    Console.WriteLine("6. View Managed Events");
                    Console.WriteLine("7. Logout");
                    Console.WriteLine("Enter Your Choice: ");
                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            staff.ViewEvents();
                            break;
                        case 2:
                            Console.WriteLine("Enter Event ID to register: ");
                            int eventId = int.Parse(Console.ReadLine());
                            var eventService = new EventService();
                            var evt = eventService.GetEventById(eventId);
                            if (evt != null)
                            {
                                staff.RegisterForEvent(evt);
                            }
                            else
                            {
                                Console.WriteLine("Event not found!");
                            }
                            break;
                        case 3:
                            Console.WriteLine("Enter Event ID to create: ");
                            eventId = int.Parse(Console.ReadLine());
                            evt = eventService.GetEventById(eventId);
                            if (evt != null)
                            {
                                staff.ManageEvent("create", evt);
                            }
                            else
                            {
                                Console.WriteLine("Event not found!");
                            }
                            break;
                        case 4:
                            Console.WriteLine("Enter Event ID to update: ");
                            eventId = int.Parse(Console.ReadLine());
                            evt = eventService.GetEventById(eventId);
                            if (evt != null)
                            {
                                staff.ManageEvent("update", evt);
                            }
                            else
                            {
                                Console.WriteLine("Event not found!");
                            }
                            break;
                        case 5:
                            Console.WriteLine("Enter Event ID to delete: ");
                            eventId = int.Parse(Console.ReadLine());
                            evt = eventService.GetEventById(eventId);
                            if (evt != null)
                            {
                                staff.ManageEvent("delete", evt);
                            }
                            else
                            {
                                Console.WriteLine("Event not found!");
                            }
                            break;
                        case 6:
                            var managedEvents = staff.GetManagedEventsForDepartment();
                            Console.WriteLine("\nManaged Events:");
                            foreach (var managedEvent in managedEvents)
                            {
                                Console.WriteLine($"Event ID: {managedEvent.EventId}");
                                Console.WriteLine($"Title: {managedEvent.Title}");
                                Console.WriteLine($"Time: {managedEvent.StartTime} - {managedEvent.EndTime}");
                                Console.WriteLine($"Location: {managedEvent.Location}");
                                Console.WriteLine($"Category: {managedEvent.Category}");
                                Console.WriteLine("------------------------");
                            }
                            break;
                        case 7:
                            _currentUser = null;
                            return;
                        default:
                            Console.WriteLine("Invalid Choice!");
                            break;
                    }
                }
                else if (_currentUser is Client client)
                {
                    Console.WriteLine("\nClient Menu:");
                    Console.WriteLine("1. View Events");
                    Console.WriteLine("2. Register for Event");
                    Console.WriteLine("3. Logout");
                    Console.WriteLine("Enter Your Choice: ");
                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            client.ViewEvents();
                            break;
                        case 2:
                            Console.WriteLine("Enter Event ID to register: ");
                            int eventId = int.Parse(Console.ReadLine());
                            var eventService = new EventService();
                            var evt = eventService.GetEventById(eventId);
                            if (evt != null)
                            {
                                client.RegisterForEvent(evt);
                            }
                            else
                            {
                                Console.WriteLine("Event not found!");
                            }
                            break;
                        case 3:
                            _currentUser = null;
                            return;
                        default:
                            Console.WriteLine("Invalid Choice!");
                            break;
                    }
                }
            }
        }

        private static void Register()
        {
            Console.WriteLine("1. Register As Staff");
            Console.WriteLine("2. Register As Client");
            Console.WriteLine("3. Exit");
            Console.WriteLine("Enter Your Choice: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter Your Name: ");
                    string name = Console.ReadLine();
                    Console.WriteLine("Enter Your Email: ");
                    string email = Console.ReadLine();
                    Console.WriteLine("Enter Your Department: ");
                    string department = Console.ReadLine();
                    Console.WriteLine("Enter Your Password: ");
                    string password = Console.ReadLine();

                    var staff = new Staff(_users.Count + 1, name, email, DateTime.Now, department);
                    _users.Add(staff);
                    Console.WriteLine("Registration Successful!");
                    break;

                case 2:
                    Console.WriteLine("Enter Your Name: ");
                    name = Console.ReadLine();
                    Console.WriteLine("Enter Your Email: ");
                    email = Console.ReadLine();
                    Console.WriteLine("Enter Your Preferred Event Category: ");
                    string preferredCategory = Console.ReadLine();
                    Console.WriteLine("Enter Your Password: ");
                    password = Console.ReadLine();

                    var client = new Client(_users.Count + 1, name, email, DateTime.Now, preferredCategory);
                    _users.Add(client);
                    Console.WriteLine("Registration Successful!");
                    break;

                case 3:
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }
        }
    }
}