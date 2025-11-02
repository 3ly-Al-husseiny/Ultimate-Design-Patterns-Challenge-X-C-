using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class MessageCachingProxy : ICachingProxy
    {
        private ThirdPartyMessageHandlingService thirdPartyMessageHanlingService;
        private Dictionary<string, string> Cach;
        public MessageCachingProxy(ThirdPartyMessageHandlingService thirdPartyMessageHanlingService)
        {
            this.thirdPartyMessageHanlingService = thirdPartyMessageHanlingService;
            Cach = new Dictionary<string, string>();
        }

        public string processMessage(string messageToProcess)
        {
            if (!Cach.ContainsKey(messageToProcess)) { 
                Cach.Add(messageToProcess, thirdPartyMessageHanlingService.processMessage(messageToProcess));
                return Cach[messageToProcess];
            }
            return Cach[messageToProcess];
        }
    }
}
