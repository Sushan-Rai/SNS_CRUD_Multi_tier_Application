using DataAccessLayer;
using Interfaces;
using Models;
using BusinessLayer.Exceptions;
using NotificationSenders;

namespace BusinessLayer
{
    public class NotificationService : INotificationService
    {
        private readonly UserRepository _userRepository;
        private readonly NotificationRepository _notificationRepository;

        public NotificationService(UserRepository userRepository, NotificationRepository notificationRepository)
        {
            _userRepository = userRepository;
            _notificationRepository = notificationRepository;
        }

        public void SendMessage(int choiceMove)
        {
            while (true)
            {
                Console.WriteLine("Please enter 1 to send the message as an email, 2 to send it as an SMS, and 3 to exit");
                int choice;

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter correct details");
                }

                if (choice == 1)
                {
                    SendNotification(Notification.NotifType.Email, choiceMove);
                }
                else if (choice == 2)
                {
                    SendNotification(Notification.NotifType.SMS, choiceMove);
                }
                else if (choice == 3)
                {
                    break;
                }
            }
        }

        private void ValidateNotification(string message, Notification.NotifType type)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new NotificationValidationException("Message should not be null or whitespaces only.");
            }
            if (message.Length < 5)
            {
                throw new NotificationValidationException("Message less than 5 characters.");
            }
            if ((type == Notification.NotifType.SMS) && (message.Length > 160))
            {
                throw new NotificationValidationException("SMS should not be more than 160 characters.");
            }
        }

        private void SendNotification(Notification.NotifType type, int choiceMove)
        {
            if(choiceMove == 1)
            {
                Console.WriteLine("Please enter the user ID you want to send this to:");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Invalid id");
                    return;
                }

                var user = _userRepository.Get(id);
                if (user == null)
                {
                    Console.WriteLine("User not found in the records.");
                    return;
                }

                Console.WriteLine($"Enter the {type} message you want to send: ");
                string message = Console.ReadLine() ?? "";

                try
                {
                    ValidateNotification(message, type);
                    INotificationSender sender;
                    Notification notification;
                    if (type == Notification.NotifType.SMS)
                    {
                        sender = new SmsNotificationSender();
                        notification = new SMSNotification();
                        notification.Message = message;
                        notification.Timestamp = DateTime.UtcNow;
                    }
                    else
                    {
                        sender = new EmailNotificationSender();
                        notification = new EmailNotification();
                        notification.Message = message;
                        notification.Timestamp = DateTime.UtcNow;
                    }
                    notification.UserId = user.Id;

                    notification = _notificationRepository.Create(notification);

                    sender.Send(user, notification);

                    Console.WriteLine($"Notification with notification id : {notification.Id} sent successfully.");

                }
                catch (NotificationValidationException ex)
                {
                    Console.WriteLine($"Validation Failed: {ex.Message}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Validation Failed: {e.Message}");
                    if (e.InnerException != null)
                    {
                        Console.WriteLine($"Inner Error: {e.InnerException.Message}");
                    }
                }
            }
            else
            {
                Console.WriteLine($"Enter the {type} message you want to send: ");
                string message = Console.ReadLine() ?? "";

                try
                {
                    ValidateNotification(message, type);
                    INotificationSender sender;

                    //Notification notification = new Notification
                    //{
                    //    Message = message,
                    //    Timestamp = DateTime.UtcNow,
                    //    TypeOfNotification = type
                    //};

                    var users = _userRepository.GetValues();

                    if(users == null || users.Count == 0)
                    {
                        Console.WriteLine("No users found to send");
                        return;
                    }
                    
                    foreach(var user in users)
                    {
                        Notification notification;
                        if (type == Notification.NotifType.SMS)
                        {
                            sender = new SmsNotificationSender();
                            notification = new SMSNotification();
                            notification.Message = message;
                            notification.Timestamp = DateTime.UtcNow;
                        }
                        else
                        {
                            sender = new EmailNotificationSender();
                            notification = new EmailNotification();
                            notification.Message = message;
                            notification.Timestamp = DateTime.UtcNow;
                        }
                        notification.UserId = user.Id;

                        notification = _notificationRepository.Create(notification);
                        sender.Send(user, notification);
                    }
                    Console.WriteLine($"Notifications sent successfully.");

                }
                catch (NotificationValidationException ex)
                {
                    Console.WriteLine($"Validation Failed: {ex.Message}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Validation Failed: {e.Message}");
                }
            }
        }
        public void DeleteNotification(int id)
        {
            try 
            {
                var notification = _notificationRepository.Delete(id);
                if(notification == null)
                {
                    Console.WriteLine("No id found in the records");
                    return;
                }
                Console.WriteLine(notification+ " deleted from the records");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        public void DisplaySentNotifications()
        {
            var notifications = _notificationRepository.GetValues();
            if(notifications == null || notifications.Count == 0)
            {
                Console.WriteLine("No notification records found.");
                return;
            }
            Console.WriteLine($"{notifications.Count} notifications found in the record");
            foreach(var notification in notifications)
            {
                Console.WriteLine("-------------------");
                Console.WriteLine(notification);
                Console.WriteLine("-------------------");
            }
        }

        public void GetNotificationById(int id)
        {
            var notification = _notificationRepository.Get(id);
            if(notification == null)
            {
                Console.WriteLine("No notification found with the given id.");
                return;
            }
            Console.WriteLine("---------------");
            Console.WriteLine(notification);
            Console.WriteLine("---------------");
        }

        public void UpdateNotification(int id)
        {
            var notification = _notificationRepository.Get(id);
            if(notification == null)
            {
                Console.WriteLine("No records found");
                return;
            }
            Console.WriteLine("Enter the updated message");
            string message = Console.ReadLine() ?? "";
            try
            {
                ValidateNotification(message, notification.TypeOfNotification);
                notification.Message = message;
                _notificationRepository.Update(id, notification);

                Console.WriteLine("Updated notification successfully");
                Console.WriteLine(notification);

            }catch(NotificationValidationException ex)
            {
                Console.WriteLine("Validation Failed: "+ex.Message);
            }catch(Exception e)
            {
                Console.WriteLine("Validation Failed: "+ e.Message);
            }
        }
    }
}