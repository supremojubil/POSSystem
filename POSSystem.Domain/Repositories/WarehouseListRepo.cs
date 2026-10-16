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
    public class WarehouseListRepo : BaseHttpRepo, IWarehouseListRepo {
        private readonly string _apiEndPoint = "api/WarehouseList";
        public WarehouseListRepo(PublicConnection publicConnection, IHttpClientFactory httpClientFactory) : base(publicConnection, httpClientFactory) {
        }

        public async Task<GetWarehouseListDTO> AddToTheDatabase(WarehouseListDTO entity) {
            var httpClient = CreateConfiguredHttpClient();
            var json = JsonConvert.SerializeObject(entity);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await httpClient.PostAsync($"{_apiEndPoint}", content);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode) {
                return JsonConvert.DeserializeObject<GetWarehouseListDTO>(returnContent);
            }
            else {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            var httpClient = CreateConfiguredHttpClient();
            HttpResponseMessage response = await httpClient.DeleteAsync($"{_apiEndPoint}/{id}");
            if (!response.IsSuccessStatusCode) {
                var returnContent = await response.Content.ReadAsStringAsync();
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
        }

        public async Task<List<GetWarehouseListDTO>> GetAllAsync() {
            var httpClient = CreateConfiguredHttpClient();
            HttpResponseMessage response = await httpClient.GetAsync(_apiEndPoint);
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
            var listToReturn = JsonConvert.DeserializeObject<List<GetWarehouseListDTO>>(returnContent);
            return listToReturn.OrderBy(c => c.WarehouseCode).ToList();
        }

        public async Task<GetWarehouseListDTO> GetByIdAsync(string id) {
            var httpClient = CreateConfiguredHttpClient();
            HttpResponseMessage response = await httpClient.GetAsync($"{_apiEndPoint}/WarehouseCode?warehouseCode={id}");
            var returnContent = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) {
                string errorMessage = ResponseExtractor.ExtractErrorMessage(returnContent);
                throw new ArgumentException(errorMessage);
            }
            return JsonConvert.DeserializeObject<GetWarehouseListDTO>(returnContent);
        }

        public Task<GetWarehouseListDTO> UpdateTheDatabase(WarehouseListDTO entity) {
            throw new NotImplementedException();
        }
    }
}
