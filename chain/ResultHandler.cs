using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.chain
{
    public class ResultHandler : BaseHandler
    {

        public ResultHandler(IHandler next) : base(next)
        {

        }
        public override void Handle(RequestContext requestContext)
        {
            requestContext.Response.IsSuccess = true;
            requestContext.Response.Message = "Request processed successfully.";
        }
    }
}