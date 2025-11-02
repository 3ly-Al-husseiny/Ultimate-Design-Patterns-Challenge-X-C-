using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class MiddlewareHandlerResponse
    {
        private string message;
        private bool hasSucceeded;

        public MiddlewareHandlerResponse(string message, bool hasSucceeded)
        {
            this.message = message;
            this.hasSucceeded = hasSucceeded;
        }

        public string getMessage() 
        {
            return message;
        }

        public bool isHasSucceeded() 
        {
            return hasSucceeded;
        }


    }
}
