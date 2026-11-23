using BaseProject.BaseClass;
using BaseProject.Infrastructure;
using Newtonsoft.Json;
using POSSystem.Domain.GetModels;
using POSSystem.Domain.Helpers;
using POSSystem.Domain.Models;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public class ProductRepo : BaseHttpRepo, IProductRepo {
        private readonly string _apiEndPoint = "api/Product";
        public ProductRepo(PublicConnection publicConnection, IHttpClientFactory httpClientFactory) : base(publicConnection, httpClientFactory) {
        }

        public async Task<GetProductDTO> AddToTheDatabase(ProductDTO entity) {
            var httpClient = CreateConfiguredHttpClient();
            var json = JsonConvert.SerializeObject(entity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PostAsync($"{_apiEndPoint}", content);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode) {
                return JsonConvert.DeserializeObject<GetProductDTO>(returnContent);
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

        public async Task<List<GetProductDTO>> GetAllAsync() {
            var httpClient = CreateConfiguredHttpClient();
            HttpResponseMessage response = await httpClient.GetAsync(_apiEndPoint);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
            var listToReturn = JsonConvert.DeserializeObject<List<GetProductDTO>>(returnContent);
            return listToReturn.OrderBy(c => c.Description).ToList();
        }

        public async Task<GetProductDTO> GetByIdAsync(long id) {
            var httpClient = CreateConfiguredHttpClient();
            HttpResponseMessage response = await httpClient.GetAsync($"{_apiEndPoint}/productCode?id={id}");
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
            return JsonConvert.DeserializeObject<GetProductDTO>(returnContent);
        }

        public async Task<List<GetProductDTO>> SearchProduct(string searchQuery, bool bAll = false) {
            var httpClient = CreateConfiguredHttpClient();
            string url = $"{_apiEndPoint}/Search?searchQuery={searchQuery}&bAll={bAll}";
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var listToReturn = JsonConvert.DeserializeObject<List<GetProductDTO>>(content);
            return listToReturn.ToList();
        }

        public async Task<GetProductDTO> UpdateTheDatabase(ProductDTO entity) {
            var httpClient = CreateConfiguredHttpClient();
            var json = JsonConvert.SerializeObject(entity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PutAsync($"{_apiEndPoint}/{entity.ProductCode}", content);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode) {
                return JsonConvert.DeserializeObject<GetProductDTO>(returnContent);
            }
            else {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
        }
    }
}
