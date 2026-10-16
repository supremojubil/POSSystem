using BaseProject.Forms;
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
    public partial class FrmProductList : BaseFormListExtendedAsync {
        private readonly FormLayer _formCaller;
        public FrmProductList(FormLayer formCaller) {
            _formCaller = formCaller;
            InitializeComponent();
            _formCaller.InitializeDGV(getProductDTODGV);
        }

        protected override Task<bool> AddNewItem() {
            return base.AddNewItem();
        }

        protected override Task<bool> DeleteItem() {
            return base.DeleteItem();
        }

        protected override Task<bool> EditItem() {
            return base.EditItem();
        }

        protected override Task RefreshListAsync() {
            return base.RefreshListAsync();
        }
    }
}
