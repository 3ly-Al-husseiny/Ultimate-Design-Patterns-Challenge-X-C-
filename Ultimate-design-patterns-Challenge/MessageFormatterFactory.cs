using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal  class MessageFormatterFactory
    {
        private MessageFormatterFactory() 
        {

        }

        public static IMessageFormatter getMessageFormatterInstance(string messageToFormat) 
        {
            if (messageToFormat.ToLower().Contains("formatted: json"))
            {
                return new JsonMessageFormatter();
            }

            if (messageToFormat.ToLower().Contains("formatted: xml"))
            {
                return new XMLMessageFormatter();
            }
            if (messageToFormat.ToLower().Contains("formatted: plain-text"))
            {
                return new PlainMessageFormatter();
            }

            throw new Exception("un supported formatting type..");
        }
    }
}
