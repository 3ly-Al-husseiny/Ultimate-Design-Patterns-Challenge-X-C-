using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class User
    {
        private string username;
        private bool isAuthenticated;
        private bool isAuthorized;
        private bool hasPassedSecurityChecks;

        public User(string username, bool isAuthenticated, bool isAuthorized, bool hasPassedSecurityChecks)
        {
            this.username = username;
            this.isAuthenticated = isAuthenticated;
            this.isAuthorized = isAuthorized;
            this.hasPassedSecurityChecks = hasPassedSecurityChecks;
        }

        public string getUsername()
        {
            return username;
        }

        public bool isAuthenticatedUser()
        {
            return isAuthenticated;
        }

        public bool isAuthorizedUser()
        {
            return isAuthorized;
        }

        public bool hasPassedSecurityChecksUser()
        {
            return hasPassedSecurityChecks;
        }

    }
}
