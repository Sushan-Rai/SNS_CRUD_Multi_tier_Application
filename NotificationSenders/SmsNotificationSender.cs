using Interfaces;
using Models;

namespace NotificationSenders
{
    public class SmsNotificationSender : INotificationSender
    {
        public void Send(User user, Notification notification)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine($"[SMS] To: {user.Phone} ({user.FirstName})");
            Console.WriteLine($"Message: {notification.Message}");
            Console.WriteLine($"Sent At: {notification.Timestamp}");
            Console.WriteLine("-------------------------");
        }
    }
}