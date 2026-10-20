using POSSystem.Domain.Repositories;
using POSSystem.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSystem {
    public partial class FrmMainNew : Form {
        private readonly IUnitOfMeasureRepo _unitRepo;
        private readonly IProductCategoryRepo _productCategoryRepo;
        private readonly FormLayer _formCaller;

        public FrmMainNew(FormLayer formCaller, IProductCategoryRepo productCategoryRepo, IUnitOfMeasureRepo unitOfMeasureRepo) {
            _formCaller = formCaller;
            _unitRepo = unitOfMeasureRepo;
            _productCategoryRepo = productCategoryRepo;
            InitializeComponent();
            InitializeDashboard();
        }

        private void InitializeDashboard() {
            this.lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
            this.lblUser.Text = "Admin";
            this.lblWelcome.Text = "Welcome back, Admin";
        }

        private void btnDashboard_Click(object sender, EventArgs e) {
            SetActiveButton(this.btnDashboard);
        }

        private void SetActiveButton(Button activeButton) {
            Button[] buttons = {
                this.btnDashboard,
                this.btnSales,
                this.btnProducts,
                this.btnCustomers,
                this.btnSuppliers,
                this.btnWarehouse,
                this.btnReceive,
                this.btnCustomerPayment,
                this.btnSupplierPayment,
                this.btnReports,
                this.btnSettings
            };
            foreach (Button button in buttons) {
                button.BackColor = Color.FromArgb(31, 41, 55);
                button.ForeColor = Color.FromArgb(209, 213, 219);
            }
            activeButton.BackColor = Color.FromArgb(37, 99, 235);
            activeButton.ForeColor = Color.White;
        }

        private void btnProducts_Click(object sender, EventArgs e) {
            _formCaller.ProductList();
        }

        private void btnUnitOfMeasure_Click(object sender, EventArgs e) {
            _formCaller.UnitOfMeasureList();
        }

        private void btnProductCategory_Click(object sender, EventArgs e) {
            _formCaller.ProductCategoryList();
        }

        private void btnUserList_Click(object sender, EventArgs e) {
            _formCaller.UserList();
        }

        private void btnWarehouse_Click(object sender, EventArgs e) {
            _formCaller.WarehouseList();
        }
    }
}
