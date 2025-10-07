using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.abstractFactory
{
    public class WindowsButton : IButton
    {
        public void HandleClick()
        {
            Console.WriteLine("Handling click for Windows Button");
        }

        public void Render()
        {
            Console.WriteLine("Rendering Windows Button");
        }
    }
}