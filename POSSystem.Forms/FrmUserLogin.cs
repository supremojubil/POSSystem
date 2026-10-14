using BaseProject.BaseClass;
using BaseProject.Forms;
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
    public partial class FrmUserLogin : Form {
        public bool IsDirty { get; private set; }
        private readonly IUserRepo _repo;
        private readonly FormLayer _formCaller;
        LogInDTO myDTO = new LogInDTO();
        public FrmUserLogin(IUserRepo repo, FormLayer formCaller) {
            _repo = repo;
            _formCaller = formCaller;
            InitializeComponent();
            IsDirty = false;
        }

        private void FrmUserLogin_Load(object sender, EventArgs e) {
            txtUsername.Focus();
            logInDTOBindingSource.DataSource = myDTO;
        }

        private void btnCancel_Click(object sender, EventArgs e) {
            Application.Exit();
        }

        private async void btnLogin_Click(object sender, EventArgs e) {
            try {
                var users = await _repo.GetAllAsync();
                if (users.Count() == 0) {
                    CBaseMessages.ShowMessage("No user detected.", "Please add admin user and try again.", "Info", CBaseMessages.MSGINFO);
                    _formCaller.ManageUser();
                    //return false;
                }
                else {
                    var result = users.FirstOrDefault(c => c.Username == myDTO.Username && c.Password == myDTO.Password);
                    if (result == null) {
                        CBaseMessages.ShowMessage("Invalid User!", "Please enter the correct username and password.", "Warning", CBaseMessages.MSGWARNING);
                        txtUsername.Focus();
                        txtPassword.Clear();
                        //return false;
                    }
                    else {
                        if (result.Status == BaseConstants.INACTIVE_STATUS) {
                            CBaseMessages.ShowMessage("Inactive User!", "Please enter the correct username and password.", "Warning", CBaseMessages.MSGWARNING);
                            //return false;
                        }
                        Global.CurrentUser = result;
                        BaseConstants.USERNAME = result.Username;
                        BaseConstants.ACCESS = result.UserLevel;
                        //return true;
                    }
                }
            }
            catch (Exception ex) {
                CBaseMessages.WarningMessage(ex.Message, "Warning");
                //return false;
            }
            finally {

            }
        }

        private void lnkConnectionSettings_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            new CCommonForms().ConnectionSettings();
        }
    }
}
