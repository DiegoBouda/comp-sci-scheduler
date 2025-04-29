using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
namespace Scheduler
{
    public class Program
    {
        private static User _currentUser;
        private static SchedulerContext context = new SchedulerContext();
        private static EventService eventService = new EventService(context);
        private static CheckInService checkInService = new CheckInService(context);
        private static ReminderService reminderSrvice = new ReminderService(context);
        private static RoomService roomService = new RoomService(context);

        public static StaffService staffService = new StaffService(context, eventService);
        private static UserService userService = new UserService(context, eventService, checkInService, reminderSrvice);
        


        public static void Main(string[] args)
        {
            using var context = new SchedulerContext();
            context.Database.EnsureCreated();
            while (true)
            {
                Console.WriteLine("Hello User!");
                Console.WriteLine("Welcome To The Comp Sci Scheduling!");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("3. Exit");
                Console.WriteLine("Enter Your Choice: ");
                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Try again.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        _currentUser = UserConsoleInterface.Login(userService);
                        if (_currentUser != null)
                        {
                            ShowUserMenu(); 
                        }
                    break;
                        
                    case 2:
                        UserConsoleInterface.RegisterUser(userService);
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

        

        

        
        private static bool ConfirmAccountDeletion()
        {
            Console.WriteLine("Are you sure you want to delete your account? This action cannot be undone. (yes/no)");
            string confirm = Console.ReadLine()?.ToLower();
            return confirm == "yes";
        }
        public static void ShowUserMenu()
        {
            while (true)
            {
                if (_currentUser is Staff staff)
                {
                    ShowStaffMenu();
                    var choice = GetUserChoice();

                    switch (choice)
                    {
                        case 1:
                            userService.ViewEventsForUser();
                            break;
                        case 2:
                            Event eventToRegister;
                            try{
                                eventToRegister = eventService.GetEventById(AskEventIdInput());
                                if (eventToRegister != null) userService.RegisterUserForEvent(staff, eventToRegister);
                                }catch (InvalidDataException ex) 
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            break;
                        case 3:
                            UserConsoleInterface.CreateNewEvent(staff,eventService, roomService, staffService);
                            break;
                        case 4:
                            HandleEventModification("update", staff);
                            break;
                        case 5:
                            HandleEventModification("delete", staff);
                            break;
                        case 6:
                            staffService.ShowManagedEvents(staff);
                            break;
                        case 7:
                            UserConsoleInterface.UpdateStaffProfile(staff, userService);
                            break;
                        case 8:
                            if (ConfirmAccountDeletion())
                            {
                                userService.DeleteAccount(staff);
                                _currentUser = null;
                                Console.WriteLine("Account deleted successfully. Returning to main menu...");
                                return;
                            }
                            break;
                        case 9:
                            _currentUser = null;
                            return;
                        default:
                            Console.WriteLine("Invalid Choice!");
                            break;
                    }
                }
                else if (_currentUser is Client client)
                {
                    ShowClientMenu();
                    var choice = GetUserChoice();

                    switch (choice)
                    {
                        case 1:
                            userService.ViewEventsForUser();
                            break;
                        case 2:
                            Event eventToRegister;
                            try{
                                eventToRegister = eventService.GetEventById(AskEventIdInput());
                                if (eventToRegister != null) userService.RegisterUserForEvent(client, eventToRegister);
                                }catch (InvalidDataException ex) 
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            break;
                        case 3:
                            UserConsoleInterface.UpdateClientProfile(client, userService);
                            break;
                        case 4:
                            if (ConfirmAccountDeletion())
                            {
                                userService.DeleteAccount(client);
                                _currentUser = null;
                                Console.WriteLine("Account deleted successfully. Returning to main menu...");
                                return;
                            }
                            break;
                        case 5:
                            _currentUser = null;
                            return;
                        default:
                            Console.WriteLine("Invalid Choice!");
                            break;
                    }
                }
            }
        }

        private static void ShowStaffMenu()
        {
            Console.WriteLine("\nStaff Menu:");
            Console.WriteLine("1. View Events");
            Console.WriteLine("2. Register for Event");
            Console.WriteLine("3. Create Event");
            Console.WriteLine("4. Update Event");
            Console.WriteLine("5. Delete Event");
            Console.WriteLine("6. View Managed Events");
            Console.WriteLine("7. Update Profile");
            Console.WriteLine("8. Delete Account");
            Console.WriteLine("9. Logout");
            Console.Write("Enter Your Choice: ");
        }

        private static void ShowClientMenu()
        {
            Console.WriteLine("\nClient Menu:");
            Console.WriteLine("1. View Events");
            Console.WriteLine("2. Register for Event");
            Console.WriteLine("3. Update Profile");
            Console.WriteLine("4. Delete Account");
            Console.WriteLine("5. Logout");
            Console.Write("Enter Your Choice: ");
        }

        private static int GetUserChoice()
        {
            return int.TryParse(Console.ReadLine(), out int choice) ? choice : -1;
        }

        private static void HandleEventModification(string action, Staff staff)
        {
            int eventId;
            try {
                eventId= AskEventIdInput();
                UserConsoleInterface.ManageEvent(staff,staffService, roomService, action, eventId);
            }
            catch (InvalidDataException ex) {
                Console.WriteLine(ex.Message);
            }
        }

        private static int AskEventIdInput()
        {
            Console.WriteLine("Enter Event ID");
            if (int.TryParse(Console.ReadLine(), out int eventId))
            {
                return eventId;
            }
            throw new InvalidDataException("Invalid eventId");
        }


        
        
    }
}