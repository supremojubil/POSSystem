using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Base {
    public class BaseCompanyConstants {
        public enum UserLevel {
            SystemAdministrator,
            Cashier,
            Inventory
        }
    }
}