using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.Mediator
{
    public class Button : Component
    {
        public void Render()
        {
            Console.WriteLine("Button rendered.");
        }

        public void Click()
        {
            Console.WriteLine("Button clicked.");
            _mediator.Notify(this, "Click");
        }
    }
}