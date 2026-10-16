using BaseProject.BaseClass;
using BaseProject.Forms;
using BaseProject.Functions;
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
    public partial class FrmUserList : BaseFormListWithSearchAsync {
        private readonly IUserRepo _repo;
        private readonly FormLayer _formCaller;

        public FrmUserList(FormLayer formCaller, IUserRepo repo) {
            _formCaller = formCaller;
            _repo = repo;
            InitializeComponent();
            _formCaller.InitializeDGV(getUserDTODGV);
        }

        protected override async Task<bool> AddNewItem() {
            return _formCaller.ManageUser();
        }

        protected override async Task<bool> DeleteItem() {
            try {
                if (getUserDTODGV.CurrentRow != null) {
                    var item = (GetUserDTO)getUserDTODGV.CurrentRow.DataBoundItem;
                    await _repo.DeleteData(item.Username, null);
                    return await Task.FromResult(true);
                }
            }
            catch (Exception e) {
                CBaseMessages.WarningMessage(e.Message, "Warning");
            }
            return await Task.FromResult(false);
        }

        protected override async Task<bool> EditItem() {
            if (getUserDTODGV.CurrentRow != null) {
                var item = (GetUserDTO)getUserDTODGV.CurrentRow.DataBoundItem;
                return await Task.FromResult(_formCaller.ManageUser(item.Username));
            }
            return await Task.FromResult(false);
        }

        protected override async Task RefreshListAsync() {
            try {
                var result = await _repo.GetAllAsync();
                getUserDTOBindingSource.DataSource = result.ToList() ?? new List<GetUserDTO>();
            }
            catch (Exception ex) {
                CBaseMessages.WarningMessage(ex.Message, "Warning");
            }
        }
    }
}
