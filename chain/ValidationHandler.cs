using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.chain
{
    public class ValidationHandler : BaseHandler
    {

        public ValidationHandler(IHandler next) : base(next)
        {

        }
        public override void Handle(RequestContext requestContext)
        {
            if (requestContext.Request.EntityId > 100)
            {
                _next.Handle(requestContext);
            }

            requestContext.Response.IsSuccess = false;
            requestContext.Response.Message = "Invalid EntityId.";
        }
    }
}