using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal abstract class AbstractMessageFormatter : IMessageFormatter
    {
        public string formatMessage(string messageToFormat)
        {
            validateMessage(messageToFormat);
            checkMessageSize(messageToFormat);
            return format(messageToFormat);
        }

        private void validateMessage(string messageToFormat) {

            Console.WriteLine("Validating message...");
        }

        private void checkMessageSize(string messageToFormat) {

            Console.WriteLine("Checking message Size");
        }


        protected abstract string format(string messageToFormat);
    }
}
