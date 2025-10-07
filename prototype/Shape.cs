using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.prototype
{
    public abstract class Shape
    {
        public int x { get; set; }
        public int y { get; set; }

        public Border Border { get; set; }

        public abstract void Render();
        public abstract Shape Clone();
    }
}