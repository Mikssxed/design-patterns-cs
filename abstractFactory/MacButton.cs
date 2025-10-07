using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.abstractFactory
{
    public class MacButton : IButton
    {
        public void HandleClick()
        {
            Console.WriteLine("Handling click for Mac Button");
        }

        public void Render()
        {
            Console.WriteLine("Rendering Mac Button");
        }
    }
}