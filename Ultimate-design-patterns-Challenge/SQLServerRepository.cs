using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class SQLServerRepository : IMessageRepository
    {
        public void saveMessage(string message)
        {
            Console.WriteLine("Saving message into SqlServer..."); ;
        }
    }
}
