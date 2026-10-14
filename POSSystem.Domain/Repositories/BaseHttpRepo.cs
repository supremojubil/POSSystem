using BaseProject.BaseClass;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public abstract class BaseHttpRepo {
        protected readonly PublicConnection _connection;
        protected readonly IHttpClientFactory _httpClientfactory;

        public BaseHttpRepo(PublicConnection publicConnection, IHttpClientFactory httpClientFactory) {
            _connection = publicConnection;
            _httpClientfactory = httpClientFactory ?? throw new ArgumentException(nameof(httpClientFactory));
        }
        protected HttpClient CreateConfiguredHttpClient(int seconds = 30) {
            if (seconds <= 0) {
                throw new ArgumentOutOfRangeException(nameof(seconds), "Timeout must be greater than zero.");
            }
            if (string.IsNullOrWhiteSpace(_connection.APIBaseUrl)) {
                throw new InvalidOperationException("The API URL has not been configured.");
            }
            if (!Uri.TryCreate(_connection.APIBaseUrl, UriKind.Absolute, out Uri apiUri)) {
                throw new InvalidOperationException("The configured API URL is invalid.");
            }
            if (apiUri.Scheme != Uri.UriSchemeHttp && apiUri.Scheme != Uri.UriSchemeHttps) {
                throw new InvalidOperationException("The API URL must use HTTP or HTTPS.");
            }
            HttpClient httpClient = _httpClientfactory.CreateClient();
            httpClient.BaseAddress = apiUri;
            httpClient.Timeout = TimeSpan.FromSeconds(seconds);
            return httpClient;
        }
    }
}
