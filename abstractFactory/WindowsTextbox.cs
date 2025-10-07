using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.abstractFactory
{
    public class WindowsTextbox : ITextbox
    {
        public void HandleInput()
        {
            Console.WriteLine("Handling input for Windows Textbox");
        }

        public void Render()
        {
            Console.WriteLine("Rendering Windows Textbox");
        }
    }
}