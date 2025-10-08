using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.Mediator
{
    public class Checkbox : Component
    {
        public void Render()
        {
            Console.WriteLine("Checkbox rendered.");
        }

        public void Check()
        {
            Console.WriteLine("Checkbox checked.");
            _mediator.Notify(this, "Check");
        }

        public void Uncheck()
        {
            Console.WriteLine("Checkbox unchecked.");
            _mediator.Notify(this, "Uncheck");
        }

        public void Save()
        {
            Console.WriteLine("Checkbox state saved.");
        }
    }
}