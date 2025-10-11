using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.decorator
{
    public class MediumPizza : IPizza
    {
        public double CalculatePrice()
        {
            return 20.0;
        }
    }
}