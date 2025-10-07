using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.prototype
{
    public class Circle : Shape
    {
        public int Radius { get; set; }
        public override void Render()
        {
            Console.WriteLine("Rendering Circle");
        }

        public override Shape Clone()
        {
            Circle cloneBase = (Circle)this.MemberwiseClone();
            cloneBase.Border = new Border
            {
                Color = this.Border.Color,
                Size = this.Border.Size
            };
            return cloneBase;
        }
    }
}