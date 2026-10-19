using BaseProject.Forms;
using POSSystem.Domain.Models;
using POSSystem.Domain.Repositories;
using BaseProject.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSystem.Forms {
    public partial class ManageWarehouseList : BaseMaintainFormAsync {
        private readonly IWarehouseListRepo _repo;
        WarehouseListDTO myDTO = new WarehouseListDTO();
        public ManageWarehouseList(IWarehouseListRepo repo) {
            _repo = repo;
            InitializeComponent();
        }

        protected override async Task OnLoadAdd() {
            myDTO = new WarehouseListDTO();
            warehouseListDTOBindingSource.DataSource = myDTO;
            warehouseListTxtBox.Clear();
            warehouseListTxtBox.Focus();
        }

        protected override async Task<bool> OnSaveAdd() {
            var result = await _repo.SaveData(myDTO, "Warehouse");
            return result != null;
        }

        private void ManageWarehouseList_Load(object sender, EventArgs e) {
            warehouseListDTOBindingSource.DataSource = myDTO;
        }
    }
}
