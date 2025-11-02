using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal interface IMiddlewareChainHandler
    {
        IMiddlewareChainHandler setNext(IMiddlewareChainHandler middlewareChainHandler);
        MiddlewareHandlerResponse handle(HttpRequest httpRequest);
    }
}
