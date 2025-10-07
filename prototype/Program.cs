using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.prototype
{
    class Program
    {
        static void Main(string[] args)
        {
            Circle circle = new Circle()
            {
                Radius = 10,
                x = 5,
                y = 5,
                Border = new Border()
                {
                    Color = "Red",
                    Size = "5px"
                }
            };

            Circle c2 = (Circle)circle.Clone();
            bool referenceEquals = circle.Border == c2.Border; // true, because it's a shallow copy
            Console.WriteLine(referenceEquals);

        }
    }
}