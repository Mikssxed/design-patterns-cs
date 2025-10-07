using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.abstractFactory
{
    public class MacTextbox : ITextbox
    {
        public void HandleInput()
        {
            Console.WriteLine("Handling input for Mac Textbox");
        }

        public void Render()
        {
            Console.WriteLine("Rendering Mac Textbox");
        }
    }
}