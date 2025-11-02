using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class HttpRequest
    {
        private string message;
        private User user;
        public HttpRequest(string message, User user)
        {
            this.message = message;
            this.user = user;
        }

        public String getMessage()
        {
            return message;
        }

        public User getUser()
        {
            return user;
        }
    }
}
