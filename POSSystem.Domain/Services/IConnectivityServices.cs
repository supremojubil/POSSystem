using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Services {
    public interface IConnectivityServices {
        Task<bool> HasInternetAsync();
    }
}
