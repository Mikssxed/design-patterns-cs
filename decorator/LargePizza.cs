using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.decorator
{
    public class LargePizza : IPizza
    {
        public double CalculatePrice()
        {
            return 25.0;
        }
    }
}