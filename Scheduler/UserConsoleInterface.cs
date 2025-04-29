namespace Scheduler
{
    public class UserConsoleInterface
    {

        public static void UpdateClientProfile(Client client, UserService userService)
        {
            Console.WriteLine("\n=== Update Client Profile ===");
            Console.WriteLine("1. Update Name");
            Console.WriteLine("2. Update Username");
            Console.WriteLine("3. Update Email");
            Console.WriteLine("4. Update Preferred Event Category");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Select an option: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                string input;
                switch (choice)
                {
                    case 1:
                        Console.Write("Enter new name: ");
                        input = Console.ReadLine();
                        client.UpdateUser(input, null, null, null);
                        break;
                    case 2:
                        Console.Write("Enter new username: ");
                        input = Console.ReadLine();
                        client.UpdateUser(null, input, null, null);
                        break;
                    case 3:
                        Console.Write("Enter new email: ");
                        input = Console.ReadLine();
                        client.UpdateUser(null, null, input, null);
                        break;
                    case 4:
                        Console.Write("Enter new preferred event category: ");
                        input = Console.ReadLine();
                        if (Enum.TryParse<EventCategory>(input, true, out var category))
                            client.UpdateUser(null, null, null, category);
                        else
                            Console.WriteLine("Invalid event category!");
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        return;
                }

                userService.UpdateUser(client);
                Console.WriteLine("Profile updated successfully!");
            }
        }



        public static void UpdateStaffProfile(Staff staff, UserService userService)
        {
            Console.WriteLine("\n=== Update Staff Profile ===");
            Console.WriteLine("1. Update Name");
            Console.WriteLine("2. Update Email");
            Console.WriteLine("3. Update Username");
            Console.WriteLine("4. Update Department");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Select an option: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        Console.Write("Enter new name: ");
                        string name = Console.ReadLine();
                        staff.UpdateUser(name, null, null, staff.Department);
                        break;
                    case 2:
                        Console.Write("Enter new email: ");
                        string email = Console.ReadLine();
                        staff.UpdateUser(null, null, email, staff.Department);
                        break;
                    case 3:
                        Console.Write("Enter new username: ");
                        string username = Console.ReadLine();
                        staff.UpdateUser(null, username, null, staff.Department);
                        break;
                    case 4:
                        Console.Write("Enter new department: ");
                        string deptInput = Console.ReadLine();
                        if (Enum.TryParse<Department>(deptInput, true, out var department))
                        {
                            staff.UpdateUser(null, null, null, department);
                        }
                        else
                        {
                            Console.WriteLine("Invalid department.");
                            return;
                        }
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        return;
                }

                userService.UpdateUser(staff);
                Console.WriteLine("Profile updated successfully!");
            }
        }



        public static void CreateNewEvent(Staff staff, EventService eventService, RoomService roomService, StaffService staffService)
        {
            Console.Write("Enter event title: ");
            string title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Event title cannot be empty");

            Console.Write("Enter room name: ");
            string roomName = Console.ReadLine();

            Room location = roomService.GetRoomByName(roomName);
            
            if (location == null)
            {
                Console.WriteLine("Room not found. Creating a new room.");
                Console.Write("Enter room type (Classroom/Office): ");
                string roomType = Console.ReadLine();

                location = roomType.ToLower() switch
                {
                    "classroom" => new Classroom
                    {
                        Name = roomName,
                        Capacity = 50
                    },
                    "office" => new Office
                    {
                        Name = roomName
                    },
                    _ => throw new ArgumentException("Invalid room type.")
                };

                roomService.AddRoom(location);
                Console.WriteLine($"Room '{roomName}' created.");
            }

            Console.Write("Enter event category: ");
            EventCategory category = Enum.Parse<EventCategory>(Console.ReadLine());

            Console.Write("Enter department: ");
            Department department = Enum.Parse<Department>(Console.ReadLine());

            Console.Write("Enter start time (MM/dd/yyyy HH:mm): ");
            if (!DateTime.TryParse(Console.ReadLine(), out var startTime) || startTime < DateTime.Now)
                throw new ArgumentException("Invalid or past start time");

            Console.Write("Enter end time (MM/dd/yyyy HH:mm): ");
            if (!DateTime.TryParse(Console.ReadLine(), out var endTime) || endTime <= startTime)
                throw new ArgumentException("End time must be after start time");

            eventService.CreateEvent(title, startTime, endTime, location, category, department);

            var createdEvent = eventService.GetAllEvents().Last();
            staffService.AssignManagedEvent(staff, createdEvent);

            Console.WriteLine($"Event '{title}' created successfully. Event ID: {createdEvent.EventId}");
        }




        public static void ManageEvent(Staff staff, StaffService staffService, RoomService roomService, string action, int eventId)
        {

            switch (action.ToLower())
            {
                case "update":
                    Console.Write("Enter new title: ");
                    string title = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(title))
                    {
                        Console.WriteLine("Title cannot be empty.");
                        return;
                    }

                    Console.Write("Enter room name: ");
                    string roomName = Console.ReadLine();
                    var room = roomService.GetRoomByName(roomName);

                    if (room == null)
                    {
                        Console.WriteLine("Room not found.");
                        Console.Write("Enter room type (Classroom/Office): ");
                        string roomType = Console.ReadLine();
                        room = roomType.ToLower() switch
                        {
                            "classroom" => new Classroom { Name = roomName, Capacity = 30 },
                            "office" => new Office { Name = roomName },
                            _ => throw new ArgumentException("Invalid room type")
                        };
                        roomService.AddRoom(room);
                    }

                    Console.Write("Enter new category: ");
                    if(!Enum.TryParse(Console.ReadLine(), out EventCategory category))
                    {
                        Console.WriteLine("Invalid category");
                        return;
                    }

                    Console.Write("Enter new start time (MM/dd/yyyy HH:mm): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime startTime) || startTime <= DateTime.Now)
                    {
                        Console.WriteLine("Invalid start time format. Start time can be in the past");
                        return;
                    }

                    Console.Write("Enter new end time (MM/dd/yyyy HH:mm): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime endTime) || endTime <= startTime)
                    {
                        Console.WriteLine("Invalid end time.");
                        return;
                    }

                    TimeSpan duration = endTime - startTime;
                    if (duration < TimeSpan.FromMinutes(15))
                    {
                        throw new ArgumentException("Event duration must be at least 15 minutes.");
                    }
                    if (duration > TimeSpan.FromHours(12))
                    {
                        throw new ArgumentException("Event duration cannot exceed 12 hours.");
                    }


                    staffService.UpdateEvent(staff, eventId, title, room, category, startTime, endTime);
                    Console.WriteLine("Event updated successfully.");
                    break;

                case "delete":
                    staffService.DeleteEvent(staff, eventId);
                    Console.WriteLine("Event deleted successfully.");
                    break;

                default:
                    Console.WriteLine("Invalid action.");
                    break;
            }
        }



        public static User Login(UserService userService)
        {
            Console.WriteLine("1. Login As Staff");
            Console.WriteLine("2. Login As Client");
            Console.WriteLine("3. Exit");
            Console.Write("Enter Your Choice: ");
            if (!int.TryParse(Console.ReadLine(), out int choice )) return null;

            string role = choice switch
            {
                1 => "staff",
                2 => "client",
                3 => "exit",
                _ => null
            };

            if (role == null)
            {
                Console.WriteLine("Invalid choice. Please select 1, 2, or 3.");
                return null;
            }

            if (role == "exit") return null;

            Console.Write("Enter Your Username: ");
            string username = Console.ReadLine();
            Console.Write("Enter Your Password: ");
            string password = Console.ReadLine();

            var user = userService.AuthenticateUser(username, password, role);
            
            if (user != null)
            {
                Console.WriteLine("Login Successful!");
                return user;
            }

            Console.WriteLine("Invalid Credentials!");
            return null;
        }
        public static void RegisterUser(UserService userService)
        {
            Console.WriteLine("1. Register As Staff");
            Console.WriteLine("2. Register As Client");
            Console.WriteLine("3. Exit");
            Console.Write("Enter Your Choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Your Name: ");
                    string staffName = Console.ReadLine();
                    Console.Write("Enter Your Username: ");
                    string staffUsername = Console.ReadLine();
                    Console.Write("Enter Your Email: ");
                    string staffEmail = Console.ReadLine();
                    Console.WriteLine("Select Your Department:");
                    foreach (var dept in Enum.GetValues(typeof(Department)))
                    {
                        Console.WriteLine($"- {dept}");
                    }
                    Console.Write("Enter Your Department: ");
                    string deptInput = Console.ReadLine();
                    Console.Write("Enter Your Password: ");
                    string staffPassword = Console.ReadLine();

                    var staffResult = userService.RegisterStaff(staffName, staffUsername, staffEmail, deptInput, staffPassword);
                    Console.WriteLine(staffResult);
                    break;

                case 2:
                    Console.Write("Enter Your Name: ");
                    string clientName = Console.ReadLine();
                    Console.Write("Enter Your Username: ");
                    string clientUsername = Console.ReadLine();
                    Console.Write("Enter Your Email: ");
                    string clientEmail = Console.ReadLine();
                    Console.WriteLine("Select Your Preferred Event Category:");
                    foreach (var cat in Enum.GetValues(typeof(EventCategory)))
                    {
                        Console.WriteLine($"- {cat}");
                    }
                    Console.Write("Enter Your Preferred Event Category: ");
                    string categoryInput = Console.ReadLine();
                    Console.Write("Enter Your Password: ");
                    string clientPassword = Console.ReadLine();

                    var clientResult = userService.RegisterClient(clientName, clientUsername, clientEmail, categoryInput, clientPassword);
                    Console.WriteLine(clientResult);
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