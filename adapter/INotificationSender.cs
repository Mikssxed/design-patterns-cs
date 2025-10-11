using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace ConsoleApp1.adapter
{
    public interface INotificationSender
    {
        void SendNotification(int userId, Notification notification);
    }
}