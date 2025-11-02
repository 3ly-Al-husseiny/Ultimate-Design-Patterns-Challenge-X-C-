using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Ultimate_design_patterns_Challenge
{
    internal class AuthenticationMiddlewareHandler : AbstracMiddlewareHandler
    {
        public MiddlewareHandlerResponse handle(HttpRequest httpRequest)
        {

            if (httpRequest.getUser().isAuthenticatedUser())
            {
                return base.handle(httpRequest);
            }
            return new MiddlewareHandlerResponse("Failed to pass authentication", false);
        }
    }
}