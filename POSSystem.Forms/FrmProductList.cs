using BaseProject.BaseClass;
using BaseProject.Forms;
using BaseProject.Infrastructure;
using POSSystem.Domain.GetModels;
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
    public partial class FrmProductList : BaseFormListWithSearchAsync {
        private readonly FormLayer _formCaller;
        private readonly IProductRepo _repo;
        public FrmProductList(FormLayer formCaller, IProductRepo repo) {
            _formCaller = formCaller;
            _repo = repo;
            InitializeComponent();
            _formCaller.InitializeDGV(getProductDTODGV);
        }

        protected override async Task<bool> AddNewItem() {
            return _formCaller.ManageProduct();
            ;
        }

        protected override async Task<bool> DeleteItem() {
            if (getProductDTODGV.CurrentRow != null) {
                var item = (GetProductDTO)getProductDTODGV.CurrentRow.DataBoundItem;
                return await _repo.DeleteData(item.ProductCode, "Product");
            }
            return false;
        }

        protected override async Task<bool> EditItem() {
            if (getProductDTODGV.CurrentRow != null) {
                var item = (GetProductDTO)getProductDTODGV.CurrentRow.DataBoundItem;
                return _formCaller.ManageProduct(item.ProductCode);
            }
            return false;
        }

        protected override async Task RefreshListAsync() {
            var result = await _repo.GetAllAsync();
            getProductDTOBindingSource.DataSource = result;
        }
    }
}
