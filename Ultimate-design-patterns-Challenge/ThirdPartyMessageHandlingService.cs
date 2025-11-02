using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class ThirdPartyMessageHandlingService
    {
        public string processMessage(string messageToProcess) 
        {
            Console.WriteLine("Processing message...");
            return messageToProcess + "Processed Successfully";
        }
    }
}
