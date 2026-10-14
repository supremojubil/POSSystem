using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Services {
    public class ConnectivityService : IConnectivityServices {
        private readonly HttpClient _httpClient;

        public ConnectivityService(IHttpClientFactory httpClientFactory) {
            if (httpClientFactory == null) {
                throw new ArgumentNullException(nameof(httpClientFactory));
            }
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(5);
        }
        public async Task<bool> HasInternetAsync() {
            try {
                using (var response = await _httpClient.GetAsync("https://clients3.google.com/generate_204")) {
                    return response.StatusCode == HttpStatusCode.NoContent;
                }
            }
            catch (HttpRequestException) {
                return false;
            }
            catch (TaskCanceledException) { 
                return false; 
            }
        }
    }
}
