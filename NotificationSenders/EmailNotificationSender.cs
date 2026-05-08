using Interfaces;
using Models;

namespace NotificationSenders
{
    public class EmailNotificationSender : INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine($"[EMAIL] To: {user.Email} ({user.FirstName})");
            Console.WriteLine($"Message: {notification.Message}");
            Console.WriteLine($"Sent At: {notification.Timestamp}");
            Console.WriteLine("-------------------------");
        }
    }
}