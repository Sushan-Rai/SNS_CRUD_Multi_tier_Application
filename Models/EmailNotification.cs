using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class EmailNotification : Notification
    {
        public EmailNotification()
        {
            TypeOfNotification = NotifType.Email;
        }
        public EmailNotification(string message, DateTime timestamp) : base(message, timestamp)
        {
            TypeOfNotification = NotifType.Email;
        }
    }
}
