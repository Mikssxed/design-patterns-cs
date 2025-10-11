using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.adapter
{
    public class SmsSenderAdapter : INotificationSender
    {
        private SmsSender _smsSender = new SmsSender();
        public void SendNotification(int userId, Notification notification)
        {
            _smsSender.SendSms(userId.ToString(), $"{notification.Title} - {notification.Body}");
        }
    }
}