using BaseProject.Forms;
using BaseProject.Functions;
using BaseProject.Infrastructure;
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
    public partial class FrmProductCategoryList : BaseFormListExtendedAsync {
        private readonly IProductCategoryRepo _repo;
        private readonly FormLayer _formCaller;
        public FrmProductCategoryList(IProductCategoryRepo repo, FormLayer formCaller) {
            _repo = repo;
            _formCaller = formCaller;
            InitializeComponent();
            _formCaller.InitializeDGV(getProductCategoryDTODGV);

        }

        protected override async Task<bool> AddNewItem() {
            return _formCaller.ManageCategory();
        }

        protected override async Task<bool> DeleteItem() {
            if (BaseFunctionDGV.GetKey(getProductCategoryDTODGV, ProductCategory.Index, out string sout)) {
                return await _repo.DeleteData(sout, "Category");
            }
            return false;
        }

        protected override async Task<bool> EditItem() {
            return _formCaller.ManageCategory();
        }

        protected override async Task RefreshListAsync() {
            var result = await _repo.GetAllAsync();
            getProductCategoryDTOBindingSource.DataSource = result;
        }
    }
}
