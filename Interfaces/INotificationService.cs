namespace Interfaces
{
    public interface INotificationService
    {
        void SendMessage(int choice);
        void DisplaySentNotifications();
        void GetNotificationById(int id);
        void DeleteNotification(int id);
        void UpdateNotification(int id);
    }
}