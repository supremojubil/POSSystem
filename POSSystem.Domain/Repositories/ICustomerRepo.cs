using BaseProject.Repository;
using POSSystem.Domain.GetModels;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public interface ICustomerRepo : IRepositoryAsync<GetCustomerDTO, CustomerDTO, long> {
        Task<List<GetCustomerDTO>> Search(string searchQuery = "", bool bAll = false);
    }
}
