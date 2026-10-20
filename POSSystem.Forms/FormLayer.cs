using BaseProject.Forms;
using Microsoft.Extensions.DependencyInjection;
using POSSystem.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Forms {
    public class FormLayer {
        private readonly IServiceProvider _serviceProvider;
        private readonly IUserRepo _userRepo;

        public FormLayer(IServiceProvider serviceProvider, IUserRepo userRepo) {
            _serviceProvider = serviceProvider;
            _userRepo = userRepo;
        }
        #region DataGridView

        public void InitializeDGV(DataGridView dgv) {
            if (dgv == null) {
                throw new ArgumentNullException(nameof(dgv));
            }
            dgv.CurrentCellDirtyStateChanged -= dgv_CurrentCellDirtyStateChanged;
            // General appearance
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.GridColor = Color.FromArgb(230, 233, 238);

            // Behavior
            dgv.StandardTab = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Row appearance
            dgv.RowTemplate.Height = 36;
            dgv.RowHeadersVisible = false;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 64, 175);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            // Alternating rows
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(45, 55, 72);
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 64, 175);

            // Column headers
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.ColumnHeadersHeight = 42;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Register checkbox handling
            dgv.CurrentCellDirtyStateChanged += dgv_CurrentCellDirtyStateChanged;
        }



        public void SetColumnColor(DataGridView dgv, int nColumnIndex) {
            if (dgv == null) {
                throw new ArgumentNullException(nameof(dgv));
            }
            if (nColumnIndex < 0 || nColumnIndex >= dgv.Columns.Count) {
                throw new ArgumentOutOfRangeException(nameof(nColumnIndex), "The column index is outside the valid range.");
            }
            DataGridViewColumn column = dgv.Columns[nColumnIndex];

            // Normal appearance
            column.DefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
            column.DefaultCellStyle.ForeColor = Color.FromArgb(30, 64, 175);
            
            // Selected appearance
            column.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            column.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
        }


        public static void dgv_CurrentCellDirtyStateChanged(object sender, EventArgs e) {
            if (sender is not DataGridView dgv) {
                return;
            }
            if (dgv.IsCurrentCellDirty && dgv.CurrentCell is DataGridViewCheckBoxCell) {
                dgv.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        #endregion

        public bool UserLogin() {
            using (var frm = _serviceProvider.GetRequiredService<FrmUserLogin>()) {
                return frm.ShowDialog() == DialogResult.OK;
            }
        }
        public bool ManageUser(string username = "") {
            var frm = _serviceProvider.GetRequiredService<ManageUser>();
            frm.m_Username = username;
            frm.FormMode = string.IsNullOrEmpty(username) ? BaseMaintainFormAsync.Form_Mode.Add : BaseMaintainFormAsync.Form_Mode.Update;
            frm.ShowDialog();
            return frm.IsDirty;
        }
        public bool ProductList() {
            var frm = _serviceProvider.GetRequiredService<FrmProductList>();
            frm.ShowDialog();
            return frm.IsDirty;
        }
        public bool ManageProduct(long pCode = 0) {
            var frm = _serviceProvider.GetRequiredService<ManageProduct>();
            frm.m_ProductCode = pCode;
            frm.FormMode = pCode <= 0 ? BaseMaintainFormAsync.Form_Mode.Add : BaseMaintainFormAsync.Form_Mode.Update;
            frm.ShowDialog();
            return frm.IsDirty;
        }
        public bool UnitOfMeasureList() {
            var frm = _serviceProvider.GetRequiredService<FrmUnitOfMeasureList>();
            frm.ShowDialog();
            return frm.IsDirty;
        }
        public bool ManageUnit() {
            var frm = _serviceProvider.GetRequiredService<ManageUnitOfMeasure>();
            frm.ShowDialog();
            return frm.IsDirty;
        }
        public bool ManageCategory() {
            var frm = _serviceProvider.GetRequiredService<ManageProductCategory>();
            frm.ShowDialog();
            return frm.IsDirty;
        }
        public bool ProductCategoryList() {
            var frm = _serviceProvider.GetRequiredService<FrmProductCategoryList>();
            frm.ShowDialog();
            return frm.IsDirty;
        }
        public bool UserList() {
            var frm = _serviceProvider.GetRequiredService<FrmUserList>();
            frm.ShowDialog();
            return frm.IsDirty;
        }
        public bool ManageWarehouse() {
            var frm = _serviceProvider.GetRequiredService<ManageWarehouseList>();
            frm.ShowDialog();
            return frm.IsDirty;
        }
        public bool WarehouseList() {
            var frm = _serviceProvider.GetRequiredService<FrmWarehouseList>();
            frm.ShowDialog();
            return frm.IsDirty;
        }
    }
}
