using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.strategy
{
    public class WalkStrategy : IRouteStrategy
    {
        public void CreateRoute(Coordinate start, Coordinate end)
        {
            Console.WriteLine($"Creating walking route from ({start.Lat}, {start.Long}) to ({end.Lat}, {end.Long})");
        }
    }
}