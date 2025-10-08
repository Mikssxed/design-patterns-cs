using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.Observer
{
    public class Subscriber : ISubscriber
    {

        public string Name { get; set; }

        public Subscriber(string name)
        {
            Name = name;
        }
        public void Update(string context)
        {
            Console.WriteLine($"Subscriber {Name} received update: {context}");
        }
    }
}