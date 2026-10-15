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
    public partial class FrmUnitOfMeasureList : BaseFormListExtendedAsync {
        private readonly IUnitOfMeasureRepo _repo;
        private readonly FormLayer _formCaller;
        public FrmUnitOfMeasureList(FormLayer formCaller, IUnitOfMeasureRepo repo) {
            _formCaller = formCaller;
            _repo = repo;
            InitializeComponent();
            _formCaller.InitializeDGV(unitOfMeasureDTODataGridView);
        }

        protected async override Task<bool> AddNewItem() {
            return _formCaller.ManageUnit(); 
        }

        protected override async Task<bool> DeleteItem() {
            if (BaseFunctionDGV.GetKey(unitOfMeasureDTODataGridView, UnitOfMeasure.Index, out string sout)) {
                return await _repo.DeleteData(sout, "Unit");
            }
            return false;
        }

        protected async override Task<bool> EditItem() {
            return _formCaller.ManageUnit();
        }

        protected override async Task RefreshListAsync() {
            var result = await _repo.GetAllAsync();
            unitOfMeasureDTOBindingSource.DataSource = result;
        }
    }
}
