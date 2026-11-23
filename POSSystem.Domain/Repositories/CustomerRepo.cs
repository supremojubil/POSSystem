using BaseProject.BaseClass;
using BaseProject.Infrastructure;
using Newtonsoft.Json;
using POSSystem.Domain.GetModels;
using POSSystem.Domain.Helpers;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public class CustomerRepo : BaseHttpRepo, ICustomerRepo {
        private readonly string _apiEndPoint = "api/Customer";
        public CustomerRepo(PublicConnection publicConnection, IHttpClientFactory httpClientFactory) : base(publicConnection, httpClientFactory) {
        }

        public async Task<GetCustomerDTO> AddToTheDatabase(CustomerDTO entity) {
            var httpClient = CreateConfiguredHttpClient();
            var json = JsonConvert.SerializeObject(entity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PostAsync($"{_apiEndPoint}", content);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode) {
                return JsonConvert.DeserializeObject<GetCustomerDTO>(returnContent);
            }
            else {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
        }

        public async Task Delete(long id, CancellationInfo cancelInfo = null) {
            var httpClient = CreateConfiguredHttpClient();
            HttpResponseMessage response = await httpClient.DeleteAsync($"{_apiEndPoint}/{id}");
            if (!response.IsSuccessStatusCode) {
                var returnContent = await response.Content.ReadAsStringAsync();
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
        }

        public async Task<List<GetCustomerDTO>> GetAllAsync() {
            var httpClient = CreateConfiguredHttpClient();
            HttpResponseMessage response = await httpClient.GetAsync(_apiEndPoint);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
            var listToReturn = JsonConvert.DeserializeObject<List<GetCustomerDTO>>(returnContent);
            return listToReturn.OrderBy(c => c.CustomerName).ToList();
        }

        public async Task<GetCustomerDTO> GetByIdAsync(long id) {
            var httpClient = CreateConfiguredHttpClient();
            HttpResponseMessage response = await httpClient.GetAsync($"{_apiEndPoint}/customerCode?id={id}");
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
            return JsonConvert.DeserializeObject<GetCustomerDTO>(returnContent);
        }

        public async Task<List<GetCustomerDTO>> Search(string searchQuery = "", bool bAll = false) {
            var httpClient = CreateConfiguredHttpClient();
            string url = $"{_apiEndPoint}/Search?searchQuery={searchQuery}&bAll={bAll}";
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var listToReturn = JsonConvert.DeserializeObject<List<GetCustomerDTO>>(content);
            return listToReturn.ToList();
        }

        public async Task<GetCustomerDTO> UpdateTheDatabase(CustomerDTO entity) {
            var httpClient = CreateConfiguredHttpClient();
            var json = JsonConvert.SerializeObject(entity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PutAsync($"{_apiEndPoint}/{entity.CustomerCode}", content);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode) {
                return JsonConvert.DeserializeObject<GetCustomerDTO>(returnContent);
            }
            else {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
        }
    }
}
