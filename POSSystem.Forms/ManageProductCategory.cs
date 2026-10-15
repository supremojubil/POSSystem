using BaseProject.Forms;
using BaseProject.Infrastructure;
using POSSystem.Domain.Models;
using POSSystem.Domain.Repositories;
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
    public partial class ManageProductCategory : BaseMaintainFormAsync {
        private readonly IProductCategoryRepo _repo;
        ProductCategoryDTO myDTO = new ProductCategoryDTO();
        public ManageProductCategory(IProductCategoryRepo repo) {
            _repo = repo;
            InitializeComponent();
        }

        protected override async Task OnLoadAdd() {
            myDTO = new ProductCategoryDTO();
            productCategoryDTOBindingSource.DataSource = myDTO;
            txtBoxProductCategory.Clear();
            txtBoxProductCategory.Focus();
        }

        protected override async Task<bool> OnSaveAdd() {
            var result = await _repo.SaveData(myDTO, "Product Category");
            return result != null;
        }

        private void ManageProductCategory_Load(object sender, EventArgs e) {
            productCategoryDTOBindingSource.DataSource = myDTO;
        }
    }
}
