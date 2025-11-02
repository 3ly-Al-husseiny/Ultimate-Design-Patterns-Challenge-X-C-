using System;

namespace Ultimate_design_patterns_Challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Ultimate Design Patterns Challenge - Testing ===\n");

            // Create the Message Controller (uses multiple patterns internally)
            MessageController controller = new MessageController();

            // Test Case 1: Successful request with authenticated and authorized user
            Console.WriteLine("--- Test Case 1: Successful Request ---");
            User authenticatedUser = new User("john_doe", true, true, true);
            HttpRequest successRequest = new HttpRequest("JSON: Hello World from authenticated user!", authenticatedUser);

            HttpResponse successResponse = controller.HttpResponseMessage(successRequest);
            PrintResponse(successResponse);

            Console.WriteLine("\n" + new string('-', 60) + "\n");

            // Test Case 2: Failed authentication
            Console.WriteLine("--- Test Case 2: Failed Authentication ---");
            User unauthenticatedUser = new User("guest_user", false, false, false);
            HttpRequest authFailRequest = new HttpRequest("XML: This should fail authentication", unauthenticatedUser);

            HttpResponse authFailResponse = controller.HttpResponseMessage(authFailRequest);
            PrintResponse(authFailResponse);

            Console.WriteLine("\n" + new string('-', 60) + "\n");

            // Test Case 3: Failed authorization (authenticated but not authorized)
            Console.WriteLine("--- Test Case 3: Failed Authorization ---");
            User unauthorizedUser = new User("limited_user", true, false, false);
            HttpRequest authzFailRequest = new HttpRequest("PLAIN: This should fail authorization", unauthorizedUser);

            HttpResponse authzFailResponse = controller.HttpResponseMessage(authzFailRequest);
            PrintResponse(authzFailResponse);

            Console.WriteLine("\n" + new string('-', 60) + "\n");

            // Test Case 4: Failed security checks (authenticated and authorized but failed security)
            Console.WriteLine("--- Test Case 4: Failed Security Checks ---");
            User securityFailUser = new User("insecure_user", true, true, false);
            HttpRequest securityFailRequest = new HttpRequest("JSON: This should fail security checks", securityFailUser);

            HttpResponse securityFailResponse = controller.HttpResponseMessage(securityFailRequest);
            PrintResponse(securityFailResponse);

            Console.WriteLine("\n" + new string('-', 60) + "\n");

            // Test Case 5: Different message formats (Factory Pattern)
            Console.WriteLine("--- Test Case 5: Different Message Formats ---");

            Console.WriteLine("\n> Testing XML Format:");
            HttpRequest xmlRequest = new HttpRequest("XML: Testing XML formatting", authenticatedUser);
            HttpResponse xmlResponse = controller.HttpResponseMessage(xmlRequest);
            PrintResponse(xmlResponse);

            Console.WriteLine("\n> Testing PLAIN Format:");
            HttpRequest plainRequest = new HttpRequest("PLAIN: Testing plain text formatting", authenticatedUser);
            HttpResponse plainResponse = controller.HttpResponseMessage(plainRequest);
            PrintResponse(plainResponse);

            Console.WriteLine("\n> Testing JSON Format (default):");
            HttpRequest jsonRequest = new HttpRequest("Random: Testing JSON as default", authenticatedUser);
            HttpResponse jsonResponse = controller.HttpResponseMessage(jsonRequest);
            PrintResponse(jsonResponse);

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("Testing Complete!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static void PrintResponse(HttpResponse response)
        {
            Console.WriteLine($"Status Code: {response.GetStatuesCode()}");
            Console.WriteLine($"Has Errors: {response.GetHasErrors()}");
            Console.WriteLine($"Error Message: {response.GetErrorMeassage() ?? "None"}");
            Console.WriteLine($"Response Body: {response.GetResponseBody() ?? "None"}");
            Console.WriteLine("Headers:");
            foreach (var header in response.GetHeaders())
            {
                Console.WriteLine($"  {header.Key}: {header.Value}");
            }
        }
    }
}
