using Models;

namespace DataAccessLayer
{
    public class NotificationRepository : AbstractRepository<int, Notification>
    {
        public NotificationRepository()
        {
            _items = new Dictionary<int, Notification>();
        }
        public Notification this[int index]
        {
            get { return _items[index]; }
            set { _items[index] = value; }
        }
        int id = 0;
        public override Notification Create(Notification notification)
        {
            notification.Id = (++id);
            _items.Add(id, notification);
            return notification;
        }
    }
}
