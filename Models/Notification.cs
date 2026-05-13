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
        public int UserId { get; set; }
        public User? User { get; set; }

        public Notification()
        {
        }

        public Notification(string message, DateTime timestamp)
        {
            Message = message;
            Timestamp = timestamp;
        }

        public override string ToString()
        {
            return $"Id : {Id}\nMessage : {Message}\ntimestamp : {Timestamp}\nNotifType : {TypeOfNotification}\nUser details as follows:\n{User}";
        }
    }
}