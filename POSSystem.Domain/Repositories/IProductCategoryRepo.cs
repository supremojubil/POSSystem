using BaseProject.Repository;
using POSSystem.Domain.GetModels;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public interface IProductCategoryRepo : IRepositoryAsync<GetProductCategoryDTO, ProductCategoryDTO, string> {
    }
}
