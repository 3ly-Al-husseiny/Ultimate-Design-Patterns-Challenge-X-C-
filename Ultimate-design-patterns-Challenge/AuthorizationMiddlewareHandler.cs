using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class AuthorizationMiddlewareHandler : AbstracMiddlewareHandler
    {
        public MiddlewareHandlerResponse handle(HttpRequest httpRequest)
        {

            if (httpRequest.getUser().isAuthorizedUser())
            {
                return base.handle(httpRequest);
            }
            return new MiddlewareHandlerResponse("Failed to pass Authorization", false);
        }
    }
}
