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
    public partial class FrmUserLogin : Form {
        public bool IsDirty { get; private set; }
        public FrmUserLogin() {
            InitializeComponent();
            IsDirty = false;
        }

        private void FrmUserLogin_Load(object sender, EventArgs e) {
            txtUsername.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e) {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e) {

        }

        private void lnkConnectionSettings_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {

        }
    }
}
