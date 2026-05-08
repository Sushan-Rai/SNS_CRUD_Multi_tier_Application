namespace Models
{
    public class Notification
    {
        public enum NotifType
        {
            Email = 1, SMS = 2
        }

        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public NotifType TypeOfNotification { get; set; }

        public Notification()
        {
        }

        public Notification(int id, string message, DateTime timestamp, NotifType typeOfNotification)
        {
            Id = id;
            Message = message;
            Timestamp = timestamp;
            TypeOfNotification = typeOfNotification;
        }

        public override string ToString()
        {
            return $"Id : {Id}\nMessage : {Message}\ntimestamp : {Timestamp}\nNotifType : {TypeOfNotification}";
        }
    }
}