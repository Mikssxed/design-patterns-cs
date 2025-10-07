using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.factory
{
    public abstract class Shape
    {
        public int x { get; set; }
        public int y { get; set; }

        public abstract void Render();
    }
}