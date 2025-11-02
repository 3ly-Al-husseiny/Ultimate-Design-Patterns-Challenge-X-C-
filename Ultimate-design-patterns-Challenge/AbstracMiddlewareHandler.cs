using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class AbstracMiddlewareHandler : IMiddlewareChainHandler
    {
        private IMiddlewareChainHandler next;

        public IMiddlewareChainHandler setNext(IMiddlewareChainHandler middlewareChainHandler)
        {
            next = middlewareChainHandler;
            return next;
        }

        public MiddlewareHandlerResponse handle(HttpRequest httpRequest)
        {
            if (next != null) 
            {
                return next.handle(httpRequest);
            }


            return new MiddlewareHandlerResponse("Succeeded to proced all checks", true);            
        }

    }
}
