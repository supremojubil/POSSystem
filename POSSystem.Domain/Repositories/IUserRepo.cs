using BaseProject.Repository;
using POSSystem.Domain.GetModels;
using POSSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Repositories {
    public interface IUserRepo : IRepositoryAsync<GetUserDTO, UserDTO, string> {
        Task UpdatePassword(UserDTOPassword item);
        Task<List<GetUserDTO>> SearchUser(string searchQuery);
    }
}
