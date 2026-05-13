using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class SMSNotification : Notification
    {
        public SMSNotification()
        {
            TypeOfNotification = NotifType.SMS;
        }
        public SMSNotification(string message, DateTime timestamp) : base(message, timestamp)
        {
            TypeOfNotification = NotifType.SMS;
        }
    }
}