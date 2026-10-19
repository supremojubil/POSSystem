using BaseProject.Forms;
using BaseProject.Functions;
using POSSystem.Domain.Repositories;
using BaseProject.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSystem.Forms {
    public partial class FrmWarehouseList : BaseFormListExtendedAsync {
        private readonly FormLayer _formCaller;
        private readonly IWarehouseListRepo _repo;
        public FrmWarehouseList(IWarehouseListRepo repo, FormLayer formCaller) {
            _repo = repo;
            _formCaller = formCaller;
            InitializeComponent();
            _formCaller.InitializeDGV(getWarehouseListDTODGV);
        }

        protected async override Task<bool> AddNewItem() {
            return _formCaller.ManageWarehouse();
        }

        protected override async Task<bool> DeleteItem() {
            if (BaseFunctionDGV.GetKey(getWarehouseListDTODGV, WarehouseCode.Index, out string sout)) {
                return await _repo.DeleteData(sout, "Warehouse");
            }
            return false;
        }

        protected async override Task RefreshListAsync() {
            var result = await _repo.GetAllAsync();
            getWarehouseListDTOBindingSource.DataSource = result;
        }
    }
}
