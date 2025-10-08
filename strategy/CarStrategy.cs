using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.strategy
{
    public class CarStrategy : IRouteStrategy
    {
        public void CreateRoute(Coordinate start, Coordinate end)
        {
            Console.WriteLine($"Creating car route from ({start.Lat}, {start.Long}) to ({end.Lat}, {end.Long})");
        }
    }
}