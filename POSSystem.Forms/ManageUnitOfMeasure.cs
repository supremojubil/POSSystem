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
    public partial class ManageUnitOfMeasure : BaseMaintainFormAsync {
        private readonly IUnitOfMeasureRepo _repo;
        UnitOfMeasureDTO myDTO = new UnitOfMeasureDTO();
        public ManageUnitOfMeasure(IUnitOfMeasureRepo repo) {
            _repo = repo;
            InitializeComponent();
        }

        protected override async Task OnLoadAdd() {
            myDTO = new UnitOfMeasureDTO();
            unitOfMeasureDTOBindingSource.DataSource = myDTO;
            txtUnitOfMeasure.Clear();
            txtUnitOfMeasure.Focus();
        }

        protected override async Task<bool> OnSaveAdd() {
            var result = await _repo.SaveData(myDTO, "Unit of measure");
            return result != null;
        }

        private void ManageUnitOfMeasure_Load(object sender, EventArgs e) {
            unitOfMeasureDTOBindingSource.DataSource = myDTO;
        }
    }
}
