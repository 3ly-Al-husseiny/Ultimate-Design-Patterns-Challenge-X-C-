using System;
using System.Collections.Generic;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    internal class MessageController
    {
        // Chain of Responsibility Pattern to process incoming HttpRequestMessage

        private IMiddlewareChainHandler middlewareChainHandler;
        private MessageProcessingFacade messageProcessingFacade;

        public MessageController() {
        
            // Initialize the middleware chain: Authentication -> Authorization -> Security
            AuthenticationMiddlewareHandler authenticationMiddleware = new AuthenticationMiddlewareHandler();
            AuthorizationMiddlewareHandler authorizationMiddleware = new AuthorizationMiddlewareHandler();
            SecurityChecks securityChecks = new SecurityChecks();
    
            authenticationMiddleware.setNext(authorizationMiddleware).setNext(securityChecks);
            this.middlewareChainHandler = authenticationMiddleware;
 
            // Initialize the facade with its dependencies
            this.messageProcessingFacade = new MessageProcessingFacade(
                new MessageAnalyzer(),
                new SQLServerRepository(),
                new MessageCachingProxy(new ThirdPartyMessageHandlingService())
            );
        }



        // Apply the Builder Pattern to construct HttpResponse objects
        public HttpResponse HttpResponseMessage(HttpRequest request)
        {
            MiddlewareHandlerResponse middlewareHandlerResponse = middlewareChainHandler.handle(request);

            if (!middlewareHandlerResponse.isHasSucceeded())
            {
                Logger.getInstance().logWarn($"Faild to process the message because of middleware " +
                    $"{middlewareHandlerResponse.getMessage()}");
                return new HttpResponse.HttpResponseBuilder()
                    .SetStatusCode(400)
                    .SetHasErrors(true)
                    .AddHeader("Content-Type", "application/json")
                    .Build();
            }

            Logger.getInstance().logWarn($"Processing Message: " +
                    $"{request.getMessage()}");

            string response = messageProcessingFacade.process(request.getMessage());
            return new HttpResponse.HttpResponseBuilder()
                .SetStatusCode(200)
                .SetErrorMessage("Successfully processed the message !" + response)
                .SetHasErrors(false)
                .AddHeader("Content-Type", "application/json")
                .Build();
        }
    }
}
