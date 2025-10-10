using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.chain
{
    public abstract class BaseHandler : IHandler
    {
        protected IHandler _next;

        public BaseHandler(IHandler next)
        {
            _next = next;
        }
        public abstract void Handle(RequestContext requestContext);
    }
}