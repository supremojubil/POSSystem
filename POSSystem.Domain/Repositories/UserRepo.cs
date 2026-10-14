using BaseProject.BaseClass;
using BaseProject.Infrastructure;
using Newtonsoft.Json;
using POSSystem.Domain.GetModels;
using POSSystem.Domain.Helpers;
using POSSystem.Domain.Models;
using POSSystem.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public class UserRepo : BaseHttpRepo, IUserRepo {
        private readonly IConnectivityServices _connectionService;
        public UserRepo(PublicConnection connection, IHttpClientFactory httpClientFactory, IConnectivityServices connectivityServices) : base(connection, httpClientFactory) {
            _connectionService = connectivityServices;
        }

        public async Task<GetUserDTO> AddToTheDatabase(UserDTO entity) {
            var httpClient = CreateConfiguredHttpClient();
            var json = JsonConvert.SerializeObject(entity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PostAsync("api/User", content);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode) {
                return JsonConvert.DeserializeObject<GetUserDTO>(returnContent);
            }
            else {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            var httpClient = CreateConfiguredHttpClient();
            string username = Uri.EscapeDataString(id);
            HttpResponseMessage response = await httpClient.DeleteAsync($"api/User/{username}");
            if (!response.IsSuccessStatusCode) {
                var returnContent = await response.Content.ReadAsStringAsync();
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
        }

        public async Task<List<GetUserDTO>> GetAllAsync() {
            var httpClient = CreateConfiguredHttpClient();
            HttpResponseMessage response = await httpClient.GetAsync("api/User");
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
            return JsonConvert.DeserializeObject<List<GetUserDTO>>(returnContent) ?? new List<GetUserDTO>();
        }

        public async Task<GetUserDTO> GetByIdAsync(string id) {
            //if (string.IsNullOrWhiteSpace(id)) {
            //    throw new ArgumentException("Username is required.", nameof(id));
            //}
            var httpClient = CreateConfiguredHttpClient();
            string username = Uri.EscapeDataString(id);
            HttpResponseMessage response = await httpClient.GetAsync($"api/User/username?username={username}");
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
            return JsonConvert.DeserializeObject<GetUserDTO>(returnContent);
        }

        public async Task<List<GetUserDTO>> SearchUser(string searchQuery) {
            //if (!await _connectionService.HasInternetAsync()) {
            //    throw new InvalidOperationException("No internet connection.");
            //}
            var httpClient = CreateConfiguredHttpClient();
            string query = Uri.EscapeDataString(searchQuery ?? string.Empty);
            HttpResponseMessage response = await httpClient.GetAsync($"api/User/search?searchQuery={query}");
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
            return JsonConvert.DeserializeObject<List<GetUserDTO>>(returnContent) ?? new List<GetUserDTO>();
        }

        public async Task UpdatePassword(UserDTOPassword item) {
            var httpClient = CreateConfiguredHttpClient();
            var json = JsonConvert.SerializeObject(item);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PutAsync("api/User/updatepassword", content);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
        }

        public async Task<GetUserDTO> UpdateTheDatabase(UserDTO entity) {
            throw new NotImplementedException();
        }
    }
}
