using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class MessageAnalyzer
    {
        public void analyzeUnFormattedMessage(string messageToAnalyze)
        {
            Console.WriteLine("analyzing un formatted message: " + messageToAnalyze);
        }

        public void analyzeFormattedMessage(string messageToAnalyze)
        {
            Console.WriteLine("analyzing Formatted message: " + messageToAnalyze);
        }
    }
}
