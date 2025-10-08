using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.Mediator
{
    public class Input : Component
    {
        public void Render()
        {
            Console.WriteLine("Input rendered.");
        }

        public void Change(string newValue)
        {
            Console.WriteLine($"Input changed to: {newValue}");
            _mediator.Notify(this, "Change");
        }
    }
}