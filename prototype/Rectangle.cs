using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.prototype
{
    public class Rectangle : Shape
    {
        public override void Render()
        {
            Console.WriteLine("Rendering Rectangle");
        }

        public override Shape Clone()
        {
            return (Rectangle)this.MemberwiseClone();
        }
    }
}