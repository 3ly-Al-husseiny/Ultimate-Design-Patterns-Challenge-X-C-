using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class XMLMessageFormatter : AbstractMessageFormatter
    {
        protected override string format(string messageToFormat)
        {
            return messageToFormat + " formatted as XML";
        }
    }
}
