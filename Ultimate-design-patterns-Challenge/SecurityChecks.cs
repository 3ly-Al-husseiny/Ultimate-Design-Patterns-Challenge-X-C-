using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class SecurityChecks : AbstracMiddlewareHandler
    {
        public MiddlewareHandlerResponse handle(HttpRequest httpRequest)
        {

            if (httpRequest.getUser().hasPassedSecurityChecksUser())
            {
                return base.handle(httpRequest);
            }
            return new MiddlewareHandlerResponse("Failed to pass Security Checks", false);
        }
    }
}
