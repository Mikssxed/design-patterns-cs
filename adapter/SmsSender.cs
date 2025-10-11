using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.adapter
{
    public class SmsSender
    {
        public void SendSms(string to, string text)
        {
            Console.WriteLine($"Sending SMS to {to}: {text}");
        }
    }
}