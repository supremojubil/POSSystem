using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Helpers {
    public class ResponseExtractor {
        private readonly string _errorResponse;

        public ResponseExtractor(string errorResponse) {
            _errorResponse = errorResponse ?? string.Empty;
        }
        public string ExtractErrorMessage() {
            if (string.IsNullOrWhiteSpace(_errorResponse)) {
                return "An unexpected error occurred.";
            }
            try {
                JObject errorObject = JObject.Parse(_errorResponse);

                // ASP.NET Core Problem Details response.
                string message = GetPropertyValue(errorObject, "detail");
                if (!string.IsNullOrWhiteSpace(message)) {
                    return message;
                }

                message = GetPropertyValue(errorObject, "title");
                if (!string.IsNullOrWhiteSpace(message)) {
                    return message;
                }
                // Legacy API error response.
                message = GetPropertyValue(errorObject, "ExceptionMessage");

                if (!string.IsNullOrWhiteSpace(message)) {
                    return message;
                }
                // Other common API error formats.
                message = GetPropertyValue(errorObject, "message");

                if (!string.IsNullOrWhiteSpace(message)) {
                    return message;
                }

                message = GetPropertyValue(errorObject, "Message");

                if (!string.IsNullOrWhiteSpace(message)) {
                    return message;
                }

                return _errorResponse;
            }
            catch {
                // The response may be plain text instead of JSON.
                return _errorResponse;
            }
        }
        public static string ExtractErrorMessage(string errorResponse) {
            ResponseExtractor extractor = new ResponseExtractor(errorResponse);
            return extractor.ExtractErrorMessage();
        }
        private static string GetPropertyValue(JObject errorObject, string propertyName) {
            JToken token = errorObject.GetValue(propertyName, StringComparison.OrdinalIgnoreCase);
            if (token == null || token.Type == JTokenType.Null) {
                return null;
            }
            return token.Type == JTokenType.String ? token.Value<string>() : token.ToString();
        }
    }
}
