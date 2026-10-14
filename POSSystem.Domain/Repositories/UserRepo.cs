using BaseProject.BaseClass;
using BaseProject.Infrastructure;
using POSSystem.Domain.GetModels;
using POSSystem.Domain.Models;
using POSSystem.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public class UserRepo : BaseHttpRepo, IUserRepo {
        private readonly IConnectivityServices _connectionService;
        public UserRepo(PublicConnection connection, IHttpClientFactory httpClientFactory, IConnectivityServices connectivityServices) : base(connection, httpClientFactory) {
            _connectionService = connectivityServices;
        }

        public async Task<GetUserDTO> AddToTheDatabase(UserDTO entity) {
            throw new NotImplementedException();
        }

        public async Task Delete(string id, CancellationInfo cancelInfo = null) {
            throw new NotImplementedException();
        }

        public async Task<List<GetUserDTO>> GetAllAsync() {
            throw new NotImplementedException();
        }

        public async Task<GetUserDTO> GetByIdAsync(string id) {
            throw new NotImplementedException();
        }

        public async Task<GetUserDTO> UpdateTheDatabase(UserDTO entity) {
            throw new NotImplementedException();
        }
    }
}
