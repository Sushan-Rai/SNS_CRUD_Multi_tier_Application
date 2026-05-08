using Models;

namespace Interfaces
{
    public interface INotificationSender
    {
        void Send(User user, Notification notification);
    }
}