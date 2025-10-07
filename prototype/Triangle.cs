using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.prototype
{
    public class Triangle : Shape
    {
        public override void Render()
        {
            Console.WriteLine("Rendering Triangle");
        }

        public override Shape Clone()
        {
            return (Triangle)this.MemberwiseClone();
        }
    }
}