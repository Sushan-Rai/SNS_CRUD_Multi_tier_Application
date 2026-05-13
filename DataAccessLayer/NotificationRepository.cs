using Microsoft.EntityFrameworkCore;
using Models;

namespace DataAccessLayer
{
    public class NotificationRepository : AbstractRepository<int, Notification>
    {
        public override Notification? Get(int key)
        {
            var notification = context.Notifications
                .Include(n => n.User)
                .SingleOrDefault(n => n.Id == key);
            return notification;
        }

        public override List<Notification> GetValues()
        {
            return context.Notifications.Include(n => n.User).ToList();
        }

    }
}
