using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.adapter
{
    public class PushSender : INotificationSender
    {
        public void SendNotification(int userId, Notification notification)
        {
            Console.WriteLine($"Sending Push Notification to user {userId}: {notification.Title} - {notification.Body}");
        }
    }
}