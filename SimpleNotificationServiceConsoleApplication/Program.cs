using Interfaces;
using DataAccessLayer;
using BusinessLayer;
using Models;

namespace Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserRepository userRepository = new UserRepository();
            NotificationRepository notificationRepository = new NotificationRepository();

            IUserService<User> userService = new UserService(userRepository);

            INotificationService notificationService = new NotificationService(userRepository, notificationRepository);

            RunApplication(userService, notificationService);
        }

        static void RunApplication(
            IUserService<User> userService,
            INotificationService notificationService)
        {
            while (true)
            {
                Console.WriteLine("---Main Menu---");
                Console.WriteLine("1. User Management");
                Console.WriteLine("2. Notification Management");
                Console.WriteLine("3. Exit");

                int choice = ReadChoice();

                switch (choice)
                {
                    case 1:
                        UserMenu(userService);
                        break;

                    case 2:
                        NotificationMenu(notificationService);
                        break;

                    case 3:
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        static void UserMenu(IUserService<User> userService)
        {
            while (true)
            {
                Console.WriteLine("---User Management---");
                Console.WriteLine("1. Create a User");
                Console.WriteLine("2. Get User by Id");
                Console.WriteLine("3. Get All Users");
                Console.WriteLine("4. Update User");
                Console.WriteLine("5. Delete User");
                Console.WriteLine("6. Back to Main Menu");

                int choice = ReadChoice();

                switch (choice)
                {
                    case 1:
                        userService.CreateUser();
                        break;

                    case 2:
                        Console.WriteLine("Enter User Id:");
                        int input = ReadChoice();
                        userService.GetUser(input);
                        break;

                    case 3:
                        userService.GetAllUsers();
                        break;

                    case 4:
                        Console.WriteLine("Enter User Id:");
                        int inp = ReadChoice();
                        userService.UpdateUser(inp);
                        break;

                    case 5:
                        Console.WriteLine("Enter User Id:");
                        int inp1 = ReadChoice();
                        userService.DeleteUser(inp1);
                        break;

                    case 6:
                        return;
                        
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        static void NotificationMenu(INotificationService notificationService)
        {
            while (true)
            {
                Console.WriteLine("---Notification Management---");
                Console.WriteLine("1. Send a Notification to a particular user");
                Console.WriteLine("2. Send a Notification to all users");
                Console.WriteLine("3. Get Notification by Id");
                Console.WriteLine("4. Get All Sent Notifications");
                Console.WriteLine("5. Update a Notification Message");
                Console.WriteLine("6. Delete a Notification");
                Console.WriteLine("7. Back to Main Menu");

                int choice = ReadChoice();

                switch (choice)
                {
                    case 1:
                        notificationService.SendMessage(choice);
                        break;

                    case 2:
                        notificationService.SendMessage(choice);
                        break;

                    case 3:
                        Console.WriteLine("Enter Notification Id:");
                        int input = ReadChoice();
                        notificationService.GetNotificationById(input);
                        break;

                    case 4:
                        notificationService.DisplaySentNotifications();
                        break;

                    case 5:
                        Console.WriteLine("Enter Notification Id to update:");
                        int input1 = ReadChoice();
                        notificationService.UpdateNotification(input1);
                        break;

                    case 6:
                        Console.WriteLine("Enter Notification Id to delete:");
                        int input2 = ReadChoice();
                        notificationService.DeleteNotification(input2);
                        break;

                    case 7:
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        static int ReadChoice()
        {
            int choice;

            while (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Enter valid number:");
            }

            return choice;
        }
    }
}