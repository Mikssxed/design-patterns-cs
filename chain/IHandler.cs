using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.chain
{
    public interface IHandler
    {
        void Handle(RequestContext requestContext);
    }
}