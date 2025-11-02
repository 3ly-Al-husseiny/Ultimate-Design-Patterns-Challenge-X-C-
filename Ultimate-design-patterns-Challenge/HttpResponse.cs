using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Ultimate_design_patterns_Challenge
{
    // Apply the Builder Pattern for the Complex Objects Creation 
    internal class HttpResponse
    {
        private int statuesCode;
        private string responseBody;
        private bool hasErrors;
        private string errorMeassage;
        private Dictionary<string, string> headers;

        private HttpResponse(int statuesCode, string responseBody,
                            bool hasErrors, string errorMeassage,
                            Dictionary<string, string> headers)
        {
            this.statuesCode = statuesCode;
            this.responseBody = responseBody;
            this.hasErrors = hasErrors;
            this.errorMeassage = errorMeassage;
            this.headers = headers;
        }

        public int GetStatuesCode()
        {
            return statuesCode;
        }

        public string GetResponseBody()
        {
            return responseBody;
        }

        public bool GetHasErrors()
        {
            return hasErrors;
        }

        public string GetErrorMeassage()
        {
            return errorMeassage;
        }

        public Dictionary<string, string> GetHeaders()
        {
            return headers;
        }


        public class HttpResponseBuilder
        {
            private int statuesCode;
            private string responseBody;
            private bool hasErrors;
            private string errorMeassage;
            private Dictionary<string, string> headers = new Dictionary<string, string>();


            public HttpResponseBuilder SetStatusCode(int statusCode)
            {
                this.statuesCode = statusCode;
                return this;
            }

            public HttpResponseBuilder SetResponseBody(string body)
            {
                this.responseBody = body;
                return this;
            }

            public HttpResponseBuilder SetHasErrors(bool errors)
            {
                this.hasErrors = errors;
                return this;
            }

            public HttpResponseBuilder SetErrorMessage(string message)
            {
                this.errorMeassage = message;
                return this;
            }

            public HttpResponseBuilder AddHeader(string key, string value)
            {
                this.headers[key] = value;
                return this;
            }

            public HttpResponse Build()
            {
                if (SetStatusCode == null)
                {
                    throw new NullReferenceException("Status Code cannot be null");
                }

                if (responseBody == null)
                { 
                    throw new NullReferenceException("Response Body cannot be null");
                }

                return new HttpResponse(statuesCode, responseBody, hasErrors,
                                        errorMeassage, headers);
            }
        }

    }
}
