using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class MessageProcessingFacade
    {

        private MessageAnalyzer messageAnalyzer;
        private IMessageRepository messageRepository;
        private ICachingProxy cachingProxy;


        public MessageProcessingFacade(MessageAnalyzer messageAnalyzer,
                                      IMessageRepository messageRepository,
                                      ICachingProxy cachingProxy)
        {
            this.messageAnalyzer = messageAnalyzer;
            this.messageRepository = messageRepository;
            this.cachingProxy = cachingProxy;
        }

        public string process(string message)
        {
            Logger.getInstance().logInfo("Analyzing Unformatted message...");

            messageAnalyzer.analyzeUnFormattedMessage(message);
            IMessageFormatter messageFormatter = MessageFormatterFactory
                                               .getMessageFormatterInstance(message);


            Logger.getInstance().logInfo("Analyzing Formatted message...");
            string formatedMessage = messageFormatter.formatMessage(message);
            
            
            Logger.getInstance().logInfo("Saving Message into database");
            messageRepository.saveMessage(formatedMessage);

            Logger.getInstance().logInfo("Processing message now...");
            return cachingProxy.processMessage(formatedMessage);

        }
    }
}
