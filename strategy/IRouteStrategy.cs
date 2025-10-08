using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.strategy
{
    public interface IRouteStrategy
    {
        void CreateRoute(Coordinate start, Coordinate end);
    }
}