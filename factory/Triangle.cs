using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.factory
{
    public class Triangle : Shape
    {
        public override void Render()
        {
            Console.WriteLine("Rendering Triangle)");
        }
    }
}