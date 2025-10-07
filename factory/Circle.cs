using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.factory
{
    public class Circle : Shape
    {
        public override void Render()
        {
            Console.WriteLine("Rendering Circle)");
        }
    }
}