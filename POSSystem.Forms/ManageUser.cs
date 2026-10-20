using AutoMapper;
using BaseProject.BaseClass;
using BaseProject.Forms;
using BaseProject.Functions;
using BaseProject.Infrastructure;
using POSSystem.Domain.Base;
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
    public partial class ManageUser : BaseMaintainFormAsync {
        private readonly IUserRepo _repo;
        private readonly IMapper _mapper;
        UserDTO myDTO = new UserDTO();
        public string m_Username;
        public ManageUser(IUserRepo repo, IMapper mapper) {
            _repo = repo;
            _mapper = mapper;
            InitializeComponent();
            BaseFunctionComboBox.FillCombo(cmbUserLevel, typeof(BaseCompanyConstants.UserLevel));
        }

        protected override async Task<bool> OnSaveAdd() {
            var result = myDTO.Validate();
            if (!result.Success) {
                CBaseMessages.WarningMessage(result.Message, "Warning");
                return false;
            }
            try {
                await _repo.SaveData(myDTO, "User");
                return await Task.FromResult(true);
            }
            catch (Exception e) {
                CBaseMessages.WarningMessage(e.Message, "Warning");
            }
            return await Task.FromResult(false);
        }

        private async void ManageUser_Load(object sender, EventArgs e) {
            switch (FormMode) {
                case Form_Mode.Add:
                    break;
                case Form_Mode.Update:
                    var tbl = await _repo.GetByIdAsync(m_Username);
                    _mapper.Map(tbl, myDTO);
                    break;
            }
            userDTOBindingSource.DataSource = myDTO;
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e) {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void cmbUserLevel_SelectedIndexChanged(object sender, EventArgs e) {
            if (cmbUserLevel.SelectedIndex != -1) {
                myDTO.UserLevel = cmbUserLevel.Text;
            }
        }
    }
}